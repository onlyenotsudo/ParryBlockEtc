using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ParryBlockEtc.Projectiles;
namespace ParryBlockEtc
{
    public partial class ParryPlayer : ModPlayer
    {
        public void PlaySuccessfulParrySound(Vector2 position)
        {
            string soundIdentifier = Juice.SuccessfulParrySoundIdentifier;
            if (!string.IsNullOrWhiteSpace(soundIdentifier))
            {
                string finalPath = soundIdentifier.Contains('/') ? soundIdentifier : "Terraria/Sounds/" + soundIdentifier;
                SoundEngine.PlaySound(new SoundStyle(finalPath), position);
            }
            else SoundEngine.PlaySound(SoundID.Item37, position);
        }
        public void PlayFailedParrySound(Vector2 position) { SoundEngine.PlaySound(SoundID.Item50, position); }
        public void PlayBlockedAttackSound(Vector2 position) { SoundEngine.PlaySound(SoundID.NPCHit4, position); }
        public void SpawnSuccessfulParryVFX(Vector2 position)
        {
            for (int i = 0; i < 25; i++)
            {
                var dust = Dust.NewDustDirect(position, 0, 0, DustID.Enchanted_Gold, 0f, 0f, 100, default, 1.8f);
                dust.velocity = new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), Main.rand.NextFloat(-2.5f, 2.5f));
                dust.noGravity = true;
            }
        }
        public void TriggerParryJuiceEffects(int parriedDamage = 0)
        {
            if (Juice.EnableHitstop && Main.netMode == NetmodeID.SinglePlayer)
            {
                int hitstopDuration = Juice.HitstopDuration;
                if (Juice.ScaleHitstopWithDamage && parriedDamage > 0)
                {
                    hitstopDuration = (int)MathHelper.Clamp(hitstopDuration + (int)(Math.Sqrt(parriedDamage) * Juice.HitstopDamageScalingFactor), 0, Juice.MaxScaledHitstopDuration);
                }
                HitstopSystem.StartHitstop(hitstopDuration);
            }
            if (Main.netMode == NetmodeID.Server) return;
            if (Juice.EnableScreenFlash) { screenFlashTimer = 6; screenFlashIntensity = Juice.ScreenFlashIntensity; screenFlashColor = Juice.ScreenFlashColor; }
            if (Juice.EnableCameraShake)
            {
                Main.instance.CameraModifiers.Add(new PunchCameraModifier(Player.Center, Main.rand.NextVector2Circular(1, 1), 4f * Juice.CameraShakeIntensity, 6f, 20, 1000f));
            }
        }
        public void ShowCounterattackText(NPC target)
        {
            Rectangle spawnRect = target.Hitbox; spawnRect.Y -= 40;
            CombatText.NewText(spawnRect, new Color(255, 170, 0), Language.GetTextValue("Mods.ParryBlockEtc.CombatText.Counterattack"), true);
        }
        public void TriggerRiposteEffects(NPC target)
        {
            string soundIdentifier = Juice.RiposteSoundIdentifier;
            if (!string.IsNullOrWhiteSpace(soundIdentifier)) SoundEngine.PlaySound(new SoundStyle(soundIdentifier.Contains('/') ? soundIdentifier : "Terraria/Sounds/" + soundIdentifier), target.Center);
            else SoundEngine.PlaySound(SoundID.Item62, target.Center);
            int dustType = (target.lifeMax > 5 && !target.dontTakeDamage && !target.buffImmune[BuffID.Bleeding]) ? DustID.Blood : DustID.RedTorch;
            for (int i = 0; i < 30; i++)
            {
                var dust = Dust.NewDustDirect(target.position, target.width, target.height, dustType, 0f, 0f, 0, default, 2.5f);
                dust.velocity = (target.Center - Player.Center).SafeNormalize(Vector2.Zero).RotatedByRandom(MathHelper.ToRadians(45)) * Main.rand.NextFloat(5f, 9f);
                dust.noGravity = true;
            }
        }
        public void SpawnStanceProjectiles()
        {
            if (Player.whoAmI != Main.myPlayer) return; 
            if (useShieldVisual || orbitingEntityIDs[0] != -1) return;
            if (specialStanceType != 1 && specialStanceType != 2 && specialStanceType != 4) return;
            int count = (specialStanceType == 4) ? (int)MathHelper.Clamp(CoreMechanics.SummonParryRadius, 3, 10) : 5;
            int type = (specialStanceType == 4) ? ModContent.ProjectileType<ParryFinch>() : ModContent.ProjectileType<OrbitingSword>();
            if (specialStanceType == 4 && WeaponRules.DisableSummonBirdsVisual) return;
            for (int i = 0; i < count; i++)
            {
                int projID = Projectile.NewProjectile(Player.GetSource_Misc("ParryStance"), Player.Center, Vector2.Zero, type, 0, 0, Player.whoAmI, i, count);
                orbitingEntityIDs[i] = projID;
            }
        }
        public void KillStanceProjectiles()
        {
            if (Main.netMode == NetmodeID.Server) return;
            for (int i = 0; i < orbitingEntityIDs.Length; i++)
            {
                if (orbitingEntityIDs[i] != -1)
                {
                    Projectile entity = Main.projectile[orbitingEntityIDs[i]];
                    if (entity.active && entity.owner == Player.whoAmI) entity.Kill();
                    orbitingEntityIDs[i] = -1;
                }
            }
        }
        private void UpdateStanceVFX()
        {
            if (specialStanceType == 0) return;
            if (specialStanceType == 3 && (!WeaponRules.DisableMagicShieldVisual || (useShieldVisual && ShieldConfig.DrawShieldMagicCircle)))
            {
                float r = (useShieldVisual && ShieldConfig.DrawShieldMagicCircle) ? ShieldConfig.ShieldMagicCircleRadius * 16f : CoreMechanics.MagicParryRadius * 16f;
                for (int i = 0; i < (int)(r / 12f) + 2; i++)
                    Dust.NewDustPerfect(Player.Center + (specialStanceRotation * 1.2f + (i * MathHelper.TwoPi / ((int)(r / 12f) + 2))).ToRotationVector2() * r, DustID.MagicMirror, Vector2.Zero, 100, Color.Cyan, 1.2f).noGravity = true;
            }
        }
        private void DrawDebugParryHitbox()
        {
            if (IsUsingMinimalistVisuals())
            {
                Rectangle r = Player.getRect();
                for (int i = 0; i < 4; i++)
                {
                    Dust.NewDustPerfect(new Vector2(r.X + (r.Width * (i / 3f)), r.Y), DustID.Vortex, Vector2.Zero, 0, default, 0.5f).noGravity = true;
                    Dust.NewDustPerfect(new Vector2(r.X + (r.Width * (i / 3f)), r.Y + r.Height), DustID.Vortex, Vector2.Zero, 0, default, 0.5f).noGravity = true;
                    Dust.NewDustPerfect(new Vector2(r.X, r.Y + (r.Height * (i / 3f))), DustID.Vortex, Vector2.Zero, 0, default, 0.5f).noGravity = true;
                    Dust.NewDustPerfect(new Vector2(r.X + r.Width, r.Y + (r.Height * (i / 3f))), DustID.Vortex, Vector2.Zero, 0, default, 0.5f).noGravity = true;
                }
            }
            else if (specialStanceType >= 1 && specialStanceType <= 4)
            {
                float radius;
                if (useShieldVisual && ShieldConfig.DrawShieldMagicCircle) radius = ShieldConfig.ShieldMagicCircleRadius * 16f;
                else if (specialStanceType == 3) radius = CoreMechanics.MagicParryRadius * 16f;
                else if (specialStanceType == 4) radius = CoreMechanics.SummonParryRadius * 16f;
                else radius = CoreMechanics.MeleeParryRadius * 16f;
                for (int i = 0; i < 36; i++) Dust.NewDustPerfect(Player.Center + MathHelper.ToRadians(i * 10).ToRotationVector2() * radius, DustID.Vortex, Vector2.Zero, 0, default, 0.5f).noGravity = true;
            }
            else
            {
                Vector2 start, end;
                if (ShouldUseAimableParry()) GetAimableParryLine(out start, out end);
                else GetParryLine(out start, out end);
                if (start != Vector2.Zero)
                {
                    for (int i = 0; i < 20; i++) Dust.NewDustPerfect(Vector2.Lerp(start, end, i / 19f), DustID.Vortex, Vector2.Zero, 0, default, 0.5f).noGravity = true;
                }
            }
        }
    }
}