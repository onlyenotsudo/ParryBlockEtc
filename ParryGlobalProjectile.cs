using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ID;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;
using ParryBlockEtc.Configs;
using ParryBlockEtc.Buffs;
namespace ParryBlockEtc
{
    public class ParryGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool isReflected;
        public bool isBeingParried;
        public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(isReflected);
        }
        public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
        {
            isReflected = bitReader.ReadBit();
        }
        public override void AI(Projectile projectile)
        {
            if (isReflected && projectile.hostile)
            {
                projectile.hostile = false;
                projectile.friendly = true;
            }
        }
        public override bool PreAI(Projectile projectile)
        {
            if (HitstopSystem.IsActive)
            {
                for (int i = 0; i < projectile.localNPCImmunity.Length; i++)
                {
                    if (projectile.localNPCImmunity[i] > 0) projectile.localNPCImmunity[i]++;
                }
                projectile.timeLeft++;
                if (projectile.frameCounter > 0) projectile.frameCounter--;
                return true;
            }
            return true;
        }
        public override bool? CanHitNPC(Projectile projectile, NPC target)
        {
            if (projectile.owner >= 0 && projectile.owner < Main.maxPlayers)
            {
                Main.player[projectile.owner].GetModPlayer<ParryPlayer>().isHittingWithProjectile = true;
            }
            return null;
        }
        public override bool CanHitPlayer(Projectile projectile, Player target)
        {
            if (isReflected) return false;
            var parryPlayer = target.GetModPlayer<ParryPlayer>();
            if (parryPlayer.CoreMechanics.ProjectileParryMode == ProjectileParryAction.Disable)
            {
                return base.CanHitPlayer(projectile, target);
            }
            if (isBeingParried) return false;
            if (parryPlayer.isInDefensiveStance && (parryPlayer.parryWindowTimer > 0 || parryPlayer.isReflectStanceActive))
            {
                if (parryPlayer.CoreMechanics.EnableUnparryableAttacks)
                {
                    var modifiers = new Player.HurtModifiers() { DamageSource = PlayerDeathReason.ByProjectile(target.whoAmI, projectile.whoAmI) };
                    int baseDamage = projectile.damage;
                    PlayerLoader.ModifyHurt(target, ref modifiers);
                    float finalDamageValue = modifiers.FinalDamage.ApplyTo(baseDamage);
                    float damageThreshold = target.statLifeMax2 * (parryPlayer.CoreMechanics.UnparryableDamageThreshold / 100f);
                    if (finalDamageValue > damageThreshold)
                    {
                        if (!parryPlayer.playedFailSoundThisTick)
                        {
                            parryPlayer.PlayFailedParrySound(target.position);
                            parryPlayer.playedFailSoundThisTick = true;
                        }
                        parryPlayer.parryWindowTimer = 0;
                        if (parryPlayer.CoreMechanics.ApplyBrokenStanceOnFailure)
                        {
                            target.AddBuff(ModContent.BuffType<BrokenStanceDebuff>(), parryPlayer.CoreMechanics.BrokenStanceDuration);
                            if (parryPlayer.CoreMechanics.PreventDamageOnBrokenStance) return false;
                        }
                        return true;
                    }
                }
                isBeingParried = true;
                if (Main.netMode == NetmodeID.SinglePlayer)
                {
                    parryPlayer.ExecuteParry_SinglePlayer_Old(projectile, projectile.Center);
                }
                else
                {
                    parryPlayer.Client_AttemptParry(projectile, projectile.Center);
                }
                return false;
            }
            return base.CanHitPlayer(projectile, target);
        }
    }
}