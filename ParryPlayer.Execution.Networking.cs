using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ID;
using Terraria.ModLoader;
using ParryBlockEtc.Projectiles;
using ParryBlockEtc.Configs;
using System;
namespace ParryBlockEtc
{
    public partial class ParryPlayer : ModPlayer
    {
        public void Server_HandleParry_NPC(short npcIndex, Vector2 parryPoint, int damageMultiplier, Vector2 clientAimDir)
        {
            NPC npc = Main.npc[npcIndex];
            if (npc == null || !npc.active) return;
            if (npc.aiStyle == NPCAIStyleID.Spell)
            {
                short ownerIndex = FindBestGuessOwnerIndexForNpc(npc);
                int pseudoProjType = GetPseudoProjectileTypeForNPC(npc.type);
                int reflectMult = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldProjectileDamageMultiplier : CoreMechanics.ReflectDamageMultiplier;
                Server_HandleParry_Projectile(-1, pseudoProjType, parryPoint, (float)npc.damage, 5f, 1, npc.velocity, ownerIndex, reflectMult, false, clientAimDir);
                npc.active = false;
                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npc.whoAmI);
            }
            else
            {
                FinalizeSuccessfulParry(npc.damage, parryPoint, grantRiposteCharge: true);
                int contactMult = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldParryDamageMultiplier : CoreMechanics.ParryDamageMultiplier;
                if (contactMult > 0)
                {
                    int finalDamage = (int)(npc.damage * (contactMult / 100f) * GetTotalDamageMultiplier());
                    isExecutingParryDamage = true;
                    Player.ApplyDamageToNPC(npc, finalDamage, npc.boss ? 0f : CalculateParryKnockback(npc.damage), npc.Center.X > Player.Center.X ? 1 : -1, false, DamageClass.Melee);
                    isExecutingParryDamage = false;
                }
                else
                {
                    float kb = npc.boss ? 0f : CalculateParryKnockback(npc.damage);
                    if (kb > 0)
                    {
                        npc.velocity += Player.DirectionTo(npc.Center) * kb;
                        npc.netUpdate = true;
                    }
                }
                npc.immune[Player.whoAmI] = 10;
            }
            var fxPacket = Mod.GetPacket();
            fxPacket.Write((byte)MessageType.ServerSpawnParryEffects);
            fxPacket.Write((byte)Player.whoAmI);
            fxPacket.WriteVector2(parryPoint);
            fxPacket.Send(-1, -1);
        }
        public void Server_HandleParry_Projectile(short originalProjWhoAmI, int originalProjType, Vector2 parryPoint, float projDamage, float projKnockback, int projPenetrate, Vector2 projVelocity, short ownerIndex, int damageMultiplier, bool applyDifficultyMultiplier = true, Vector2? clientAimDir = null)
        {
            FinalizeSuccessfulParry((int)projDamage, parryPoint, grantRiposteCharge: false);
            if (CoreMechanics.ProjectileParryMode == ProjectileParryAction.Absorb)
            {
                var absorbPacket = Mod.GetPacket();
                absorbPacket.Write((byte)MessageType.ServerSpawnParryEffects);
                absorbPacket.Write((byte)Player.whoAmI);
                absorbPacket.WriteVector2(parryPoint);
                absorbPacket.Send(-1, -1);
                return;
            }
            float finalDamageMultiplier = (damageMultiplier / 100f) * GetTotalDamageMultiplier();
            if (applyDifficultyMultiplier) finalDamageMultiplier *= GetDifficultyMultiplier();
            NPC aim = FindNearestNPCToPoint(parryPoint, 1200f);
            Vector2 direction = (CoreMechanics.ProjectileReflectionMode == ReflectionBehavior.AimAtMouse && clientAimDir.HasValue) ? clientAimDir.Value :
                                (CoreMechanics.ProjectileReflectionMode == ReflectionBehavior.TrueReflection && projVelocity.LengthSquared() > 0.001f) ? -Vector2.Normalize(projVelocity) :
                                (aim != null) ? parryPoint.DirectionTo(aim.Center) :
                                (projVelocity.LengthSquared() > 0.001f ? -Vector2.Normalize(projVelocity) : Main.rand.NextVector2Unit());
            float speed = MathHelper.Clamp(projVelocity.Length(), 7f, 14f);
            bool becomesHoming = ShouldBecomeHomingProjectile(originalProjType);
            int finalProjType = becomesHoming ? ModContent.ProjectileType<ReflectedProjectile>() : originalProjType;
            int id = Projectile.NewProjectile(Player.GetSource_Misc("ParryReflect"), parryPoint, direction * speed, finalProjType, (int)(projDamage * finalDamageMultiplier), CalculateParryKnockback((int)projDamage), Player.whoAmI);
            if (id < Main.maxProjectiles)
            {
                Projectile newProj = Main.projectile[id];
                newProj.penetrate = becomesHoming ? 1 : projPenetrate;
                newProj.friendly = true;
                newProj.hostile = false;
                newProj.GetGlobalProjectile<ParryGlobalProjectile>().isReflected = true;
                NetMessage.SendData(MessageID.SyncProjectile, -1, -1, null, id);
            }
            if (Main.projectile.IndexInRange(originalProjWhoAmI))
            {
                Main.projectile[originalProjWhoAmI].active = false;
                NetMessage.SendData(MessageID.KillProjectile, -1, Player.whoAmI, null, originalProjWhoAmI);
            }
            var fxPacket = Mod.GetPacket();
            fxPacket.Write((byte)MessageType.ServerSpawnParryEffects);
            fxPacket.Write((byte)Player.whoAmI);
            fxPacket.WriteVector2(parryPoint);
            fxPacket.Send(-1, -1);
        }
        public void FinalizeSuccessfulParry(int parriedDamage = 0, Vector2? parryPoint = null, bool grantRiposteCharge = true)
        {
            if (CoreMechanics.ResetCooldownOnSuccess) { parryCooldownTimer = 0; Player.ClearBuff(ModContent.BuffType<ParryCooldownDebuff>()); }
            successfulParryInCurrentWindow = true;
            if (Combo.EnableComboSystem)
            {
                if (comboCount < Combo.MaxCombo) comboCount++;
                comboTimer = Combo.ComboTimerDuration;
                if (Player.whoAmI == Main.myPlayer && Combo.ShowComboCombatText && comboCount >= Combo.MinComboForText)
                    CombatText.NewText(Player.getRect(), Combo.ComboTextColor, Language.GetTextValue("Mods.ParryBlockEtc.CombatText.ComboHit", comboCount), true);
            }
            if (grantRiposteCharge && Riposte.EnableRiposte) riposteIsCharged = true;
            if (Riposte.EnableSummonerBuff && (Player.slotsMinions > 0 || Player.numMinions > 0 || summonRiposteStacks > 0))
            {
                if (summonRiposteStacks < Riposte.MaxBuffStacks) summonRiposteStacks++;
                Player.AddBuff(ModContent.BuffType<SummonRiposteBuff>(), Riposte.SummonerBuffDuration);
            }
            int immunityFrames = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldImmunityFrames : Timings.ImmunityFramesOnSuccess;
            if (immunityFrames > 0)
            {
                parryImmunityTimer = immunityFrames;
                if (Player.immuneTime < immunityFrames) Player.immuneTime = immunityFrames;
                Player.immune = true;
            }
            TriggerParryJuiceEffects(parriedDamage);
            if (Knockback.EnableKnockbackOnPlayer && parryPoint.HasValue)
            {
                playerKnockbackDelayTimer = HitstopSystem.HitstopTicks;
                QueuePlayerKnockback(parriedDamage, parryPoint.Value);
                if (playerKnockbackDelayTimer <= 0) ApplyDelayedPlayerKnockback();
            }
            if (specialStanceType == 0) parryAnimationTimer = ParryAnimationDuration;
            int mana = 0; int healFlat = 0; int healPerc = 0;
            float rewardMult = GetComboRewardMultiplier();
            if (useShieldVisual && !ShieldConfig.UseWeaponConfigs)
            {
                mana = (int)(ShieldConfig.ShieldManaOnParry * rewardMult);
                healFlat = (int)(ShieldConfig.ShieldHealOnParry * rewardMult);
                healPerc = (int)(ShieldConfig.ShieldHealPercentOnParry * rewardMult);
            }
            else
            {
                if (CoreMechanics.EnableManaScaling) mana = Math.Min(CoreMechanics.MaxScaledMana, CoreMechanics.ScalingManaBase + (int)(parriedDamage * (CoreMechanics.ScalingManaCoefficient / 100f)));
                else mana = CoreMechanics.ManaOnParry;
                mana = (int)(mana * rewardMult);
                healFlat = (int)(CoreMechanics.HealOnParry * rewardMult);
                healPerc = (int)(CoreMechanics.HealOnParryPercent * rewardMult);
            }
            if (isReflectStanceActive && CoreMechanics.EnableReflectStanceManaCost)
            {
                int reflectCost = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldManaCost : CoreMechanics.ReflectStanceManaDrain;
                Player.statMana = Math.Max(0, Player.statMana - reflectCost);
            }
            else
            {
                ApplyRewards(mana, healFlat, healPerc);
            }
        }
        public void ApplyRewards(int mana, int healFlat, int healPercent)
        {
            if (Player.whoAmI != Main.myPlayer) return;
            if (mana != 0)
            {
                Player.statMana += mana;
                if (Player.statMana < 0) Player.statMana = 0;
                if (Player.statMana > Player.statManaMax2) Player.statMana = Player.statManaMax2;
                if (mana > 0)
                {
                    CombatText.NewText(Player.getRect(), CombatText.HealMana, mana); 
                }
                else
                {
                    if (Juice.ShowManaConsumptionText)
                    {
                        CombatText.NewText(Player.getRect(), Juice.ManaConsumptionTextColor, System.Math.Abs(mana));
                    }
                }
            }
            int totalHeal = healFlat + (int)(Player.statLifeMax2 * (healPercent / 100f));
            if (totalHeal != 0)
            {
                Player.statLife += totalHeal;
                if (Player.statLife < 0) Player.statLife = 0; 
                if (Player.statLife > Player.statLifeMax2) Player.statLife = Player.statLifeMax2;
                if (totalHeal > 0)
                {
                    CombatText.NewText(Player.getRect(), CombatText.HealLife, totalHeal); 
                }
                else
                {
                    CombatText.NewText(Player.getRect(), CombatText.DamagedFriendly, System.Math.Abs(totalHeal)); 
                }
            }
        }
    }
}