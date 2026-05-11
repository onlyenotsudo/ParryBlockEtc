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
        public void TriggerRecoilAnimation()
        {
            parryAnimationTimer = ParryAnimationDuration;
        }
        public void ExecuteParry_SinglePlayer_Old(Entity target, Vector2 parryPoint)
        {
            if (parryWindowTimer <= 0 && !isReflectStanceActive) return;
            if (target is Projectile && CoreMechanics.ProjectileParryMode == ProjectileParryAction.Disable) return;
            parryWindowTimer = 0;
            int parriedDamage = (target is Projectile p) ? p.damage : ((target is NPC n) ? n.damage : 0);
            PlaySuccessfulParrySound(parryPoint);
            SpawnSuccessfulParryVFX(parryPoint);
            FinalizeSuccessfulParry(parriedDamage, parryPoint, grantRiposteCharge: true);
            Vector2 direction = Vector2.Zero;
            float speed;
            if (target is NPC npc && npc.aiStyle == NPCAIStyleID.Spell)
            {
                direction = (npc.velocity.LengthSquared() > 0.01f) ? -Vector2.Normalize(npc.velocity) : parryPoint.DirectionTo(Main.MouseWorld);
                speed = MathHelper.Clamp(npc.velocity.Length(), 5f, 10f);
                int mult = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldProjectileDamageMultiplier : CoreMechanics.ReflectDamageMultiplier;
                int pseudoProjType = GetPseudoProjectileTypeForNPC(npc.type);
                int damage = (int)(npc.damage * (mult / 100f) * GetTotalDamageMultiplier());
                npc.active = false;
                int id = Projectile.NewProjectile(Player.GetSource_Misc("ParryReflectNpc"), parryPoint, direction * speed, pseudoProjType, damage, CalculateParryKnockback(parriedDamage), Player.whoAmI);
                if (id < Main.maxProjectiles) Main.projectile[id].GetGlobalProjectile<ParryGlobalProjectile>().isReflected = true;
            }
            else if (target is Projectile originalProj && originalProj.active)
            {
                if (CoreMechanics.ProjectileParryMode == ProjectileParryAction.Absorb) return;
                ReflectionBehavior mode = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldReflectionMode : CoreMechanics.ProjectileReflectionMode;
                direction = (mode == ReflectionBehavior.AimAtMouse) ? parryPoint.DirectionTo(Main.MouseWorld) :
                            (mode == ReflectionBehavior.TrueReflection && originalProj.velocity.LengthSquared() > 0.001f) ? -Vector2.Normalize(originalProj.velocity) :
                            (FindNearestNPCToPoint(parryPoint) is NPC targetNpc) ? parryPoint.DirectionTo(targetNpc.Center) :
                            (originalProj.velocity.LengthSquared() > 0.001f ? -Vector2.Normalize(originalProj.velocity) : parryPoint.DirectionTo(Main.MouseWorld));
                speed = MathHelper.Clamp(originalProj.velocity.Length(), 7f, 14f);
                int mult = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldProjectileDamageMultiplier : CoreMechanics.ReflectDamageMultiplier;
                float damageMultiplier = (mult / 100f) * GetDifficultyMultiplier() * GetTotalDamageMultiplier();
                int damage = (int)(originalProj.damage * damageMultiplier);
                int finalProjType = ShouldBecomeHomingProjectile(originalProj.type) ? ModContent.ProjectileType<ReflectedProjectile>() : originalProj.type;
                int id = Projectile.NewProjectile(Player.GetSource_Misc("ParryReflect"), parryPoint, direction * speed, finalProjType, damage, CalculateParryKnockback(parriedDamage), Player.whoAmI, originalProj.ai[0], originalProj.ai[1]);
                if (id < Main.maxProjectiles)
                {
                    var newProj = Main.projectile[id];
                    newProj.friendly = true;
                    newProj.hostile = false;
                    newProj.GetGlobalProjectile<ParryGlobalProjectile>().isReflected = true;
                }
                originalProj.active = false;
            }
            else if (target is NPC meleeNpc)
            {
                int mult = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldParryDamageMultiplier : CoreMechanics.ParryDamageMultiplier;
                if (mult > 0)
                {
                    float damageMultiplier = (mult / 100f) * GetTotalDamageMultiplier();
                    isExecutingParryDamage = true;
                    Player.ApplyDamageToNPC(meleeNpc, (int)(meleeNpc.damage * damageMultiplier), meleeNpc.boss ? 0f : CalculateParryKnockback(parriedDamage), meleeNpc.Center.X > Player.Center.X ? 1 : -1, false, DamageClass.Melee);
                    isExecutingParryDamage = false;
                }
                else
                {
                    float kb = meleeNpc.boss ? 0f : CalculateParryKnockback(parriedDamage);
                    if (kb > 0)
                    {
                        meleeNpc.velocity += Player.DirectionTo(meleeNpc.Center) * kb;
                        meleeNpc.netUpdate = true;
                    }
                }
                meleeNpc.immune[Player.whoAmI] = 10;
            }
        }
        public void Client_AttemptParry(Entity target, Vector2 parryPoint)
        {
            if (parryWindowTimer <= 0 && !isReflectStanceActive) return;
            if (target is Projectile && CoreMechanics.ProjectileParryMode == ProjectileParryAction.Disable) return;
            parryWindowTimer = 0;
            int targetDamage = (target is NPC n) ? n.damage : ((Projectile)target).damage;
            FinalizeSuccessfulParry(targetDamage, parryPoint, grantRiposteCharge: true);
            Vector2 clientAimDir = (Main.MouseWorld - parryPoint).SafeNormalize(Vector2.Zero);
            int mult;
            if (target is NPC npc && npc.aiStyle == NPCAIStyleID.Spell || target is Projectile)
            {
                mult = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldProjectileDamageMultiplier : CoreMechanics.ReflectDamageMultiplier;
            }
            else
            {
                mult = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldParryDamageMultiplier : CoreMechanics.ParryDamageMultiplier;
            }
            if (target is NPC npcRef)
            {
                var packet = Mod.GetPacket();
                packet.Write((byte)MessageType.PlayerParriedNPC);
                packet.Write((byte)Player.whoAmI);
                packet.Write((short)npcRef.whoAmI);
                packet.WriteVector2(parryPoint);
                packet.Write(mult);
                packet.WriteVector2(clientAimDir);
                packet.Send();
            }
            else if (target is Projectile proj && proj.active)
            {
                short ownerIndex = FindBestGuessOwnerIndex(proj);
                var packet = Mod.GetPacket();
                packet.Write((byte)MessageType.PlayerParriedProjectile);
                packet.Write((byte)Player.whoAmI);
                packet.Write((short)proj.whoAmI);
                packet.Write((int)proj.type);
                packet.WriteVector2(parryPoint);
                packet.Write((int)proj.damage);
                packet.Write((float)proj.knockBack);
                packet.Write((int)proj.penetrate);
                packet.WriteVector2(proj.velocity);
                packet.Write((short)ownerIndex);
                packet.Write(mult);
                packet.WriteVector2(clientAimDir);
                packet.Send();
                if (CoreMechanics.ProjectileParryMode == ProjectileParryAction.Reflect) proj.active = false;
            }
        }
    }
}