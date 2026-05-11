using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ParryBlockEtc.Projectiles;
using ParryBlockEtc.Configs;
namespace ParryBlockEtc
{
    public partial class ParryPlayer : ModPlayer
    {
        private bool IsNpcProjectile(NPC npc)
        {
            return npc.active && npc.aiStyle == NPCAIStyleID.Spell;
        }
        private int GetPseudoProjectileTypeForNPC(int npcType)
        {
            if (npcType == NPCID.WaterSphere)
                return ModContent.ProjectileType<ReflectedWaterSphere>();
            return ModContent.ProjectileType<ReflectedProjectile>();
        }
        public void Server_HandleParry_Deathray(int projDamage, Vector2 parryPoint, int damageMultiplier, Vector2 velocity)
        {
        }
        private float CalculateParryKnockback(int parriedDamage)
        {
            bool enableEnemyKb = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.EnableShieldKnockbackOnEnemy : Knockback.EnableKnockbackOnEnemy;
            if (!enableEnemyKb) return 0f;
            if (useShieldVisual && !ShieldConfig.UseWeaponConfigs)
            {
                return ShieldConfig.ShieldEnemyKnockbackStrength / 5f;
            }
            if (Knockback.ScaleKnockbackWithDamage)
            {
                return Math.Min(parriedDamage / 10f, 20f);
            }
            else
            {
                return Knockback.FixedKnockbackValue / 5f;
            }
        }
        private float GetTieredKnockback(float baseKnockback)
        {
            if (baseKnockback > 8.0f) baseKnockback = 8f + (baseKnockback - 8f) * 0.9f;
            if (baseKnockback > 10.0f) baseKnockback = 10f + (baseKnockback - 10f) * 0.8f;
            if (baseKnockback > 12.0f) baseKnockback = 12f + (baseKnockback - 12f) * 0.7f;
            if (baseKnockback > 14.0f) baseKnockback = 14f + (baseKnockback - 14f) * 0.6f;
            if (baseKnockback > 16.0f) baseKnockback = 16f;
            return baseKnockback;
        }
        private void QueuePlayerKnockback(int parriedDamage, Vector2 parryPoint)
        {
            Item held = Player.HeldItem;
            if (held != null && !held.IsAir)
            {
                if (Knockback.DisableKnockbackForRanged && held.DamageType.CountsAsClass(DamageClass.Ranged)) return;
                if (Knockback.DisableKnockbackForMagic && held.DamageType.CountsAsClass(DamageClass.Magic)) return;
                if (Knockback.DisableKnockbackForSummon && held.DamageType.CountsAsClass(DamageClass.Summon)) return;
            }
            float baseStrength;
            if (useShieldVisual && !ShieldConfig.UseWeaponConfigs)
            {
                baseStrength = ShieldConfig.ShieldPlayerKnockbackStrength / 5f;
            }
            else if (Knockback.ScaleKnockbackWithDamage)
            {
                baseStrength = Knockback.UseConsistentPogoScaling ? 5f + (parriedDamage / 15f) : parriedDamage / 10f;
            }
            else
            {
                baseStrength = Knockback.FixedKnockbackValue / 5f;
            }
            float finalStrength = GetTieredKnockback(baseStrength);
            if (finalStrength <= 0) return;
            Vector2 recoilDir;
            if (Knockback.PlayerKnockbackMode == KnockbackBehavior.Directional)
            {
                if (ShouldUseAimableParry() || useShieldVisual)
                {
                    float calcRotation = netArmRotation;
                    if (!useShieldVisual)
                    {
                        bool isChanneled = IsChanneledTool(held);
                        bool isStandardAimLogic = (specialStanceType == 5) || (specialStanceType == 7) || (specialStanceType != 6 && CoreMechanics.ParryStyle == ParryStyleChoice.StandardAim && !isChanneled);
                        if (isStandardAimLogic)
                        {
                            calcRotation -= (MathHelper.PiOver2 * Player.direction);
                        }
                    }
                    recoilDir = -(calcRotation + MathHelper.PiOver2).ToRotationVector2();
                }
                else
                {
                    recoilDir = (Player.Center - parryPoint).SafeNormalize(new Vector2(0, -1));
                }
                Vector2 finalVelocity = recoilDir * finalStrength;
                if (recoilDir.Y >= 0) finalVelocity.Y -= (2f + (finalStrength * 0.25f));
                delayedPlayerKnockbackVelocity = finalVelocity;
            }
            else
            {
                int direction = Player.Center.X > parryPoint.X ? 1 : -1;
                delayedPlayerKnockbackVelocity = new Vector2(finalStrength * direction, -(2f + (finalStrength * 0.25f)));
            }
        }
        private short FindBestGuessOwnerIndex(Projectile proj)
        {
            float bestDistSq = 800f * 800f; short ownerIndex = -1;
            for (short i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.active && !npc.friendly)
                {
                    float dist = npc.DistanceSQ(proj.Center);
                    if (dist < bestDistSq) { bestDistSq = dist; ownerIndex = i; }
                }
            }
            return ownerIndex;
        }
        private short FindBestGuessOwnerIndexForNpc(NPC npc)
        {
            float bestDistSq = 1200f * 1200f; short ownerIndex = -1;
            int[] casterTypes = { NPCID.DarkCaster, NPCID.FireImp, NPCID.Tim, NPCID.GoblinSummoner, NPCID.DiabolistRed, NPCID.DiabolistWhite };
            for (short i = 0; i < Main.maxNPCs; i++)
            {
                NPC potentialOwner = Main.npc[i];
                if (potentialOwner.active && !potentialOwner.friendly)
                {
                    bool isCaster = false;
                    foreach (int type in casterTypes) { if (potentialOwner.type == type) { isCaster = true; break; } }
                    if (isCaster)
                    {
                        float dist = potentialOwner.DistanceSQ(npc.Center);
                        if (dist < bestDistSq) { bestDistSq = dist; ownerIndex = i; }
                    }
                }
            }
            return ownerIndex;
        }
        private NPC FindNearestNPCToPoint(Vector2 point, float maxDistance = 1000f)
        {
            NPC closestNPC = null;
            float closestDistSq = maxDistance * maxDistance;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.active && !npc.friendly && npc.CanBeChasedBy())
                {
                    if (!Collision.CanHitLine(point, 1, 1, npc.Center, 1, 1)) continue;
                    float distSq = npc.DistanceSQ(point);
                    if (distSq < closestDistSq) { closestDistSq = distSq; closestNPC = npc; }
                }
            }
            return closestNPC;
        }
        private float GetDifficultyMultiplier()
        {
            if (Main.masterMode) return 6f;
            if (Main.expertMode) return 4f;
            return 2f;
        }
        private bool ShouldBecomeHomingProjectile(int type)
        {
            switch (type)
            {
                case ProjectileID.WaterStream:
                case ProjectileID.BallofFire:
                case ProjectileID.InfernoHostileBolt:
                case ProjectileID.Fireball:
                case ProjectileID.EyeLaser:
                case ProjectileID.DeathLaser:
                case ProjectileID.UFOLaser:
                case ProjectileID.SaucerDeathray:
                case ProjectileID.SaucerMissile:
                case ProjectileID.SaucerScrap:
                    return true;
                default:
                    return false;
            }
        }
    }
}