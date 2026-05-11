using System;
using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
namespace ParryBlockEtc.Projectiles
{
	public class OrbitingSword : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_" + 48.ToString();
		public override void SetDefaults()
		{
			base.Projectile.width = 14;
			base.Projectile.height = 28;
			base.Projectile.friendly = false;
			base.Projectile.hostile = false;
			base.Projectile.penetrate = -1;
			base.Projectile.timeLeft = 30; 
			base.Projectile.tileCollide = false;
			base.Projectile.ignoreWater = true;
			base.Projectile.netImportant = true;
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
			float radius = parryPlayer.CoreMechanics.MeleeParryRadius * 16f;
			int index = (int)Projectile.ai[0];
			int total = (int)Projectile.ai[1];
			if (total <= 0) total = 5; 
			float angle = parryPlayer.specialStanceRotation + (index * MathHelper.TwoPi / total);
			Projectile.Center = player.Center + angle.ToRotationVector2() * radius;
			Projectile.rotation = angle + MathHelper.PiOver2;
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