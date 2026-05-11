using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ID;
using ParryBlockEtc.Configs;
using ParryBlockEtc.Buffs;
namespace ParryBlockEtc
{
    public partial class ParryPlayer : ModPlayer
    {
        public override bool PreItemCheck()
        {
            if (isInDefensiveStance || HitstopSystem.IsActive) return false;
            return base.PreItemCheck();
        }
        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            if (isInDefensiveStance)
            {
                if (!useShieldVisual && !IsUsingMinimalistVisuals())
                {
                    PlayerDrawLayers.HeldItem.Hide();
                }
                if (useShieldVisual)
                {
                    PlayerDrawLayers.Shield.Hide();
                }
            }
        }
        public override void PreUpdate()
        {
            if (HitstopSystem.IsActive)
            {
                Player.position = Player.oldPosition;
                Player.velocity = Vector2.Zero;
                if (Player.bodyFrameCounter > 0) Player.bodyFrameCounter--;
                if (Player.headFrameCounter > 0) Player.headFrameCounter--;
                if (Player.legFrameCounter > 0) Player.legFrameCounter--;
            }
            isRiposteStrike = false;
            _appliedRiposteEffectsThisTick = false;
            isHittingWithProjectile = false;
        }
        public override bool ImmuneTo(PlayerDeathReason damageSource, int cooldownCounter, bool dodgeable)
        {
            if (parryImmunityTimer > 0) return true;
            return base.ImmuneTo(damageSource, cooldownCounter, dodgeable);
        }
        public override bool FreeDodge(Player.HurtInfo info)
        {
            if (!isInDefensiveStance || parryWindowTimer <= 0) return false;
            Entity attacker = null;
            if (info.DamageSource.SourceNPCIndex != -1) attacker = Main.npc[info.DamageSource.SourceNPCIndex];
            else if (info.DamageSource.SourceProjectileLocalIndex != -1) attacker = Main.projectile[info.DamageSource.SourceProjectileLocalIndex];
            if (attacker is Projectile && CoreMechanics.ProjectileParryMode == ProjectileParryAction.Disable)
            {
                return false;
            }
            if (attacker is Projectile p && p.GetGlobalProjectile<ParryGlobalProjectile>().isBeingParried) return true;
            if (CoreMechanics.EnableUnparryableAttacks)
            {
                var modifiers = new Player.HurtModifiers() { DamageSource = info.DamageSource };
                PlayerLoader.ModifyHurt(Player, ref modifiers);
                float finalDamageValue = modifiers.FinalDamage.ApplyTo(info.Damage);
                float damageThreshold = Player.statLifeMax2 * (CoreMechanics.UnparryableDamageThreshold / 100f);
                if (finalDamageValue > damageThreshold)
                {
                    if (!playedFailSoundThisTick) { PlayFailedParrySound(Player.position); playedFailSoundThisTick = true; }
                    parryWindowTimer = 0;
                    ResetCombo();
                    if (CoreMechanics.ApplyBrokenStanceOnFailure)
                    {
                        Player.AddBuff(ModContent.BuffType<BrokenStanceDebuff>(), CoreMechanics.BrokenStanceDuration);
                        if (CoreMechanics.PreventDamageOnBrokenStance)
                        {
                            return true;
                        }
                    }
                    return false;
                }
            }
            if (attacker != null)
            {
                if (Main.netMode == NetmodeID.SinglePlayer) ExecuteParry_SinglePlayer_Old(attacker, attacker.Center);
                else Client_AttemptParry(attacker, attacker.Center);
            }
            return true;
        }
        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (isInDefensiveStance)
            {
                int reduction = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldBlockDamageReduction : CoreMechanics.BlockDamageReduction;
                modifiers.FinalDamage *= (1f - reduction / 100f);
                if (parryWindowTimer <= 0) { PlayBlockedAttackSound(Player.position); }
            }
        }
        public override void OnHurt(Player.HurtInfo info)
        {
            ResetCombo();
            base.OnHurt(info);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (isHittingWithProjectile || isExecutingParryDamage) return;
            if (Riposte.EnableRiposte && riposteIsCharged)
            {
                modifiers.FinalDamage *= (Riposte.RiposteDamageMultiplier / 100f) * GetTotalDamageMultiplier();
                isRiposteStrike = true;
                riposteIsCharged = false;
            }
        }
        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (isExecutingParryDamage || proj.GetGlobalProjectile<ParryGlobalProjectile>().isReflected) return;
            if (Riposte.EnableRiposte && riposteIsCharged)
            {
                if (proj.minion && Riposte.PreventMinionsFromUsingRiposte)
                {
                    return;
                }
                modifiers.FinalDamage *= (Riposte.RiposteDamageMultiplier / 100f) * GetTotalDamageMultiplier();
                isRiposteStrike = true;
                riposteIsCharged = false;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (isHittingWithProjectile || _justHitWithProjectile || isExecutingParryDamage) return;
            if (isRiposteStrike && !_appliedRiposteEffectsThisTick)
            {
                _appliedRiposteEffectsThisTick = true;
                ShowCounterattackText(target);
                TriggerRiposteEffects(target);
            }
        }
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            _justHitWithProjectile = true;
            if (proj.GetGlobalProjectile<ParryGlobalProjectile>().isReflected)
            {
                if (!_appliedRiposteEffectsThisTick) { ShowCounterattackText(target); _appliedRiposteEffectsThisTick = true; }
                float comboRewardMult = GetComboRewardMultiplier();
                ApplyRewards(
                    (int)(CoreMechanics.ManaOnReflectedHit * comboRewardMult),
                    (int)(CoreMechanics.HealOnReflectedHit * comboRewardMult),
                    (int)(CoreMechanics.HealOnReflectedHitPercent * comboRewardMult)
                );
            }
            else
            {
                if (isRiposteStrike && !_appliedRiposteEffectsThisTick)
                {
                    _appliedRiposteEffectsThisTick = true;
                    ShowCounterattackText(target);
                    TriggerRiposteEffects(target);
                }
            }
        }
    }
}