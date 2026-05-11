using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace ParryBlockEtc
{
    public class ReflectedWaterSphere : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 100;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.alpha = 255; 
            Projectile.extraUpdates = 2; 
        }
        public override void AI()
        {
            for (int i = 0; i < 2; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Water, 0f, 0f, 100, default, 1f);
                Dust dust = Main.dust[dustIndex];
                dust.noGravity = true;
                dust.velocity *= 0.1f;
                dust.velocity.Y -= 0.2f;
            }
        }
    }
}