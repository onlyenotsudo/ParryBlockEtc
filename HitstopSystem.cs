using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
namespace ParryBlockEtc
{
    public class HitstopSystem : ModSystem
    {
        public static int HitstopTicks { get; private set; }
        public static bool IsActive => HitstopTicks > 0;
        private bool wasHitstoppedLastFrame;
        private Vector2[] savedGorePositions = new Vector2[Main.maxGore];
        private Vector2[] savedGoreVelocities = new Vector2[Main.maxGore];
        private float[] savedGoreRotations = new float[Main.maxGore];
        public static void StartHitstop(int ticks)
        {
            if (ticks > HitstopTicks)
            {
                HitstopTicks = ticks;
            }
        }
        public override void PostUpdateEverything()
        {
            if (HitstopTicks > 0)
            {
                HitstopTicks--;
            }
        }
        public override void PreUpdateGores()
        {
            if (IsActive && !wasHitstoppedLastFrame)
            {
                for (int i = 0; i < Main.maxGore; i++)
                {
                    Gore gore = Main.gore[i];
                    if (gore.active)
                    {
                        savedGorePositions[i] = gore.position;
                        savedGoreVelocities[i] = gore.velocity;
                        savedGoreRotations[i] = gore.rotation;
                    }
                }
            }
            wasHitstoppedLastFrame = IsActive;
        }
        public override void PostUpdateGores()
        {
            if (IsActive)
            {
                for (int i = 0; i < Main.maxGore; i++)
                {
                    Gore gore = Main.gore[i];
                    if (gore.active)
                    {
                        gore.position = savedGorePositions[i];
                        gore.velocity = savedGoreVelocities[i];
                        gore.rotation = savedGoreRotations[i];
                        gore.timeLeft++; 
                    }
                }
            }
        }
    }
}