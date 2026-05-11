using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
namespace ParryBlockEtc
{
    public class HitstopGlobalNPC : GlobalNPC
    {
        private Vector2 savedVelocity;
        private bool savedNoGravity;
        private float savedRotation;
        private int savedDirection; 
        private bool wasFrozen;
        public override bool InstancePerEntity => true;
        public override bool PreAI(NPC npc)
        {
            if (!HitstopSystem.IsActive && wasFrozen)
            {
                npc.velocity = savedVelocity;
                npc.noGravity = savedNoGravity;
                npc.rotation = savedRotation;
                npc.direction = savedDirection; 
                wasFrozen = false;
            }
            if (HitstopSystem.IsActive)
            {
                if (!wasFrozen)
                {
                    savedVelocity = npc.velocity;
                    savedNoGravity = npc.noGravity;
                    savedRotation = npc.rotation;
                    savedDirection = npc.direction; 
                    wasFrozen = true;
                }
                npc.noGravity = true;
                npc.velocity = Vector2.Zero;
                npc.rotation = savedRotation;
                npc.direction = savedDirection; 
                if (npc.frameCounter > 0) npc.frameCounter--;
                for (int i = 0; i < npc.immune.Length; i++)
                {
                    if (npc.immune[i] > 0) npc.immune[i]++;
                }
                return false;
            }
            return true;
        }
    }
    public class HitstopGlobalProjectile : GlobalProjectile
    {
        private Vector2 savedVelocity;
        private Vector2 savedPosition;
        private float savedRotation;
        private bool wasFrozen;
        public override bool InstancePerEntity => true;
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
            }
            return true;
        }
        public override void PostAI(Projectile projectile)
        {
            if (!HitstopSystem.IsActive && wasFrozen)
            {
                projectile.velocity = savedVelocity;
                projectile.rotation = savedRotation;
                wasFrozen = false;
            }
            if (HitstopSystem.IsActive)
            {
                if (!wasFrozen)
                {
                    savedVelocity = projectile.velocity;
                    savedPosition = projectile.position;
                    savedRotation = projectile.rotation;
                    wasFrozen = true;
                }
                projectile.position = savedPosition;
                projectile.velocity = Vector2.Zero;
                projectile.rotation = savedRotation;
            }
        }
        public override bool ShouldUpdatePosition(Projectile projectile)
        {
            if (HitstopSystem.IsActive) return false;
            return true;
        }
    }
}