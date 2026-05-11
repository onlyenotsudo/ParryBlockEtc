using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ParryBlockEtc.Configs;
namespace ParryBlockEtc
{
    public class JuiceEffectsSystem : ModSystem
    {
        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            if (Main.netMode == Terraria.ID.NetmodeID.Server) return;
            var player = Main.LocalPlayer;
            var parryPlayer = player.GetModPlayer<ParryPlayer>();
            var juiceConfig = ModContent.GetInstance<ParryConfig>().Juice;
            if (parryPlayer.screenFlashTimer > 0)
            {
                float maxTime = 6f; 
                float opacity = (parryPlayer.screenFlashTimer / maxTime) * juiceConfig.ScreenFlashIntensity;
                spriteBatch.Draw(
                    TextureAssets.MagicPixel.Value, 
                    new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                    juiceConfig.ScreenFlashColor * opacity
                );
            }
        }
    }
}