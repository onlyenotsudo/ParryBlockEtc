using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ParryBlockEtc.Configs;
using ParryBlockEtc.Buffs;
namespace ParryBlockEtc
{
    public partial class ParryPlayer : ModPlayer
    {
        private bool CheckSingleNPCCollision(NPC npc, out Vector2 hitPoint)
        {
            hitPoint = npc.Center;
            bool useCircle = (specialStanceType >= 1 && specialStanceType <= 4);
            if (IsUsingMinimalistVisuals()) return npc.getRect().Intersects(Player.getRect());
            if (useCircle)
            {
                float radius = (specialStanceType == 3) ? CoreMechanics.MagicParryRadius * 16f :
                               (specialStanceType == 4) ? CoreMechanics.SummonParryRadius * 16f : CoreMechanics.MeleeParryRadius * 16f;
                if (useShieldVisual && ShieldConfig.DrawShieldMagicCircle) radius = ShieldConfig.ShieldMagicCircleRadius * 16f;
                if (Vector2.Distance(Player.Center, npc.Center) <= radius + (npc.width / 2f))
                {
                    hitPoint = Player.Center + Player.DirectionTo(npc.Center) * radius;
                    return true;
                }
                return false;
            }
            GetAimableParryLine(out Vector2 start, out Vector2 end);
            if (start != end && Collision.CheckAABBvLineCollision(npc.position, npc.Size, start, end))
            {
                hitPoint = npc.Center.ClosestPointOnLine(start, end);
                return true;
            }
            return false;
        }
        private void ProcessImmediateReflectionNPC(NPC npc, Vector2 hitPoint)
        {
            if (Main.netMode == NetmodeID.SinglePlayer) ExecuteParry_SinglePlayer_Old(npc, hitPoint);
            else Client_AttemptParry(npc, hitPoint);
        }
        public void ContinuousProjectileReflectCheck()
        {
            if (CoreMechanics.ProjectileParryMode == ProjectileParryAction.Disable) return;
            int manaCost = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldManaCost : CoreMechanics.ManaCost;
            if (Player.statMana < manaCost && !CoreMechanics.AllowStanceWithoutMana) return;
            var grid = ModContent.GetInstance<CollisionSystem>().hostileProjectileGrid;
            Point centerCell = new Point((int)Player.Center.X / CollisionSystem.CellSize, (int)Player.Center.Y / CollisionSystem.CellSize);
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    if (grid.TryGetValue(new Point(centerCell.X + x, centerCell.Y + y), out var projs))
                    {
                        for (int i = 0; i < projs.Count; i++)
                        {
                            Projectile proj = projs[i];
                            var gProj = proj.GetGlobalProjectile<ParryGlobalProjectile>();
                            if (!gProj.isReflected && !gProj.isBeingParried && CheckSingleProjectileCollision(proj, out Vector2 hitPoint))
                            {
                                ProcessImmediateReflection(proj, hitPoint);
                            }
                        }
                    }
                }
            }
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.active && npc.aiStyle == NPCAIStyleID.Spell && CheckSingleNPCCollision(npc, out Vector2 hitPoint))
                {
                    ProcessImmediateReflectionNPC(npc, hitPoint);
                }
            }
        }
        private void ProcessImmediateReflection(Projectile proj, Vector2 hitPoint)
        {
            if (CoreMechanics.EnableUnparryableAttacks)
            {
                var modifiers = new Player.HurtModifiers() { DamageSource = PlayerDeathReason.ByProjectile(Player.whoAmI, proj.whoAmI) };
                int baseDamage = proj.damage;
                PlayerLoader.ModifyHurt(Player, ref modifiers);
                float finalDamageValue = modifiers.FinalDamage.ApplyTo(baseDamage);
                float damageThreshold = Player.statLifeMax2 * (CoreMechanics.UnparryableDamageThreshold / 100f);
                if (finalDamageValue > damageThreshold)
                {
                    if (!playedFailSoundThisTick)
                    {
                        PlayFailedParrySound(Player.position);
                        playedFailSoundThisTick = true;
                    }
                    if (CoreMechanics.ApplyBrokenStanceOnFailure)
                    {
                        Player.AddBuff(ModContent.BuffType<BrokenStanceDebuff>(), CoreMechanics.BrokenStanceDuration);
                    }
                    return;
                }
            }
            proj.GetGlobalProjectile<ParryGlobalProjectile>().isBeingParried = true;
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                ExecuteParry_SinglePlayer_Old(proj, hitPoint);
            }
            else
            {
                Client_AttemptParry(proj, hitPoint);
            }
        }
        private bool CheckSingleProjectileCollision(Projectile proj, out Vector2 hitPoint)
        {
            hitPoint = proj.Center;
            bool useCircle = specialStanceType >= 1 && specialStanceType <= 4;
            if (IsUsingMinimalistVisuals())
            {
                return proj.Hitbox.Intersects(Player.getRect());
            }
            if (useCircle)
            {
                float radius = (specialStanceType == 3) ? CoreMechanics.MagicParryRadius * 16f :
                               (specialStanceType == 4) ? CoreMechanics.SummonParryRadius * 16f : CoreMechanics.MeleeParryRadius * 16f;
                if (useShieldVisual && ShieldConfig.DrawShieldMagicCircle) radius = ShieldConfig.ShieldMagicCircleRadius * 16f;
                if (Vector2.Distance(Player.Center, proj.Center) <= radius)
                {
                    hitPoint = Player.Center + Player.DirectionTo(proj.Center) * radius;
                    return true;
                }
                return false;
            }
            GetAimableParryLine(out Vector2 start, out Vector2 end);
            if (start != end && Collision.CheckAABBvLineCollision(proj.position, proj.Size, start, end))
            {
                hitPoint = proj.Center.ClosestPointOnLine(start, end);
                return true;
            }
            return false;
        }
        public void UnifiedParryCheck()
        {
            Entity target = FindParryTarget(out Vector2 hitPoint);
            if (target == null) return;
            if (target is Projectile p) p.GetGlobalProjectile<ParryGlobalProjectile>().isBeingParried = true;
            if (CoreMechanics.EnableUnparryableAttacks)
            {
                int baseDamage = (target is Projectile proj) ? proj.damage : ((target is NPC npc) ? npc.damage : 0);
                var modifiers = new Player.HurtModifiers() { DamageSource = PlayerDeathReason.ByProjectile(Player.whoAmI, target.whoAmI) };
                PlayerLoader.ModifyHurt(Player, ref modifiers);
                float finalDamageValue = modifiers.FinalDamage.ApplyTo(baseDamage);
                float damageThreshold = Player.statLifeMax2 * (CoreMechanics.UnparryableDamageThreshold / 100f);
                if (finalDamageValue > damageThreshold)
                {
                    if (!playedFailSoundThisTick)
                    {
                        PlayFailedParrySound(Player.position);
                        playedFailSoundThisTick = true;
                    }
                    parryWindowTimer = 0;
                    if (CoreMechanics.ApplyBrokenStanceOnFailure)
                    {
                        Player.AddBuff(ModContent.BuffType<BrokenStanceDebuff>(), CoreMechanics.BrokenStanceDuration);
                    }
                    return;
                }
            }
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                ExecuteParry_SinglePlayer_Old(target, hitPoint);
            }
            else
            {
                Client_AttemptParry(target, hitPoint);
            }
        }
        private Entity FindParryTarget(out Vector2 hitPoint)
        {
            Entity target = null;
            float closestSq = float.MaxValue;
            hitPoint = Vector2.Zero;
            if (CoreMechanics.ParryContactWithWeapon)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];
                    if (npc.active && !npc.friendly && npc.damage > 0 && !npc.dontTakeDamage)
                    {
                        bool hit = false;
                        Vector2 tempPoint = npc.Center;
                        if (IsUsingMinimalistVisuals()) hit = npc.getRect().Intersects(Player.getRect());
                        else if (specialStanceType >= 1 && specialStanceType <= 4) hit = Vector2.Distance(Player.Center, npc.Center) <= (CoreMechanics.MeleeParryRadius * 16f) + (npc.width / 2f);
                        else
                        {
                            GetAimableParryLine(out var s, out var e);
                            if (s != e) { hit = Collision.CheckAABBvLineCollision(npc.position, npc.Size, s, e); tempPoint = npc.Center.ClosestPointOnLine(s, e); }
                        }
                        if (hit)
                        {
                            float dist = Player.DistanceSQ(npc.Center);
                            if (dist < closestSq) { closestSq = dist; target = npc; hitPoint = tempPoint; }
                        }
                    }
                }
            }
            if (CoreMechanics.ProjectileParryMode != ProjectileParryAction.Disable)
            {
                var grid = ModContent.GetInstance<CollisionSystem>().hostileProjectileGrid;
                Point centerCell = new Point((int)Player.Center.X / CollisionSystem.CellSize, (int)Player.Center.Y / CollisionSystem.CellSize);
                for (int x = -1; x <= 1; x++)
                {
                    for (int y = -1; y <= 1; y++)
                    {
                        if (grid.TryGetValue(new Point(centerCell.X + x, centerCell.Y + y), out var projs))
                        {
                            foreach (var proj in projs)
                            {
                                if (CheckSingleProjectileCollision(proj, out Vector2 tempPoint))
                                {
                                    float dist = Player.DistanceSQ(proj.Center);
                                    if (dist < closestSq) { closestSq = dist; target = proj; hitPoint = tempPoint; }
                                }
                            }
                        }
                    }
                }
            }
            return target;
        }
    }
}