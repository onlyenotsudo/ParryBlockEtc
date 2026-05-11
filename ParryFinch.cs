using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace ParryBlockEtc.Projectiles
{
    public class ParryFinch : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BabyBird;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 24;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.damage = 0;
            Projectile.knockBack = 0;
            Projectile.minion = false;
            Projectile.minionSlots = 0f;
            Projectile.netImportant = true;
        }
        public override bool PreAI()
        {
            return true;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            var parryPlayer = player.GetModPlayer<ParryPlayer>();
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }
            if (parryPlayer.isInDefensiveStance)
            {
                Projectile.timeLeft = 2;
                Projectile.alpha = 0;
            }
            else
            {
                Projectile.alpha = 255;
                return;
            }
            float radius = parryPlayer.CoreMechanics.SummonParryRadius * 16f;
            int index = (int)Projectile.ai[0];
            int total = (int)Projectile.ai[1];
            if (total <= 0) total = 1;
            float angle = parryPlayer.specialStanceRotation + (index * MathHelper.TwoPi / total);
            Projectile.Center = player.Center + angle.ToRotationVector2() * radius;
            Projectile.spriteDirection = (angle.ToRotationVector2().X > 0f) ? 1 : -1;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4) Projectile.frame = 0;
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return false;
        }
        public override bool CanHitPlayer(Player target) => false;
        public override bool? CanHitNPC(NPC target) => false;
        public override bool CanHitPvp(Player target) => false;
        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => false;
    }
}