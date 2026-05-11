using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
namespace ParryBlockEtc
{
    public class ParryWeaponDrawLayer : Terraria.ModLoader.PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.ArmOverItem);
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) {
            var p = drawInfo.drawPlayer.GetModPlayer<ParryPlayer>();
            return p.isInDefensiveStance && !p.useShieldVisual && !p.IsUsingMinimalistVisuals();
        }
        protected override void Draw(ref PlayerDrawSet drawInfo) {
            var p = drawInfo.drawPlayer.GetModPlayer<ParryPlayer>();
            PlayerDrawLayers.HeldItem.Hide();
            Texture2D tex; Rectangle src; Vector2 pos; float rot; Vector2 orig; float sc; SpriteEffects eff;
            if (p.ShouldUseAimableParry()) {
                p.GetAimableParryMetrics(drawInfo, out tex, out src, out pos, out rot, out orig, out sc, out eff);
                if (tex != null) {
                    drawInfo.DrawDataCache.Add(new DrawData(tex, pos - Main.screenPosition, src, Lighting.GetColor(drawInfo.drawPlayer.Center.ToTileCoordinates()), rot, orig, sc, eff, 0));
                }
            } else {
                p.GetParryMetrics(drawInfo, out tex, out src, out pos, out rot, out orig, out sc, out eff);
                if (tex != null) {
                    drawInfo.DrawDataCache.Add(new DrawData(tex, (pos - Main.screenPosition).ToPoint().ToVector2(), src, Lighting.GetColor(drawInfo.drawPlayer.Center.ToTileCoordinates()), rot, orig, sc, eff, 0));
                }
            }
        }
    }
    public class ParryShieldDrawLayer : Terraria.ModLoader.PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.ArmOverItem);
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) {
            var p = drawInfo.drawPlayer.GetModPlayer<ParryPlayer>();
            return p.isInDefensiveStance && (p.useShieldVisual || p.IsUsingMinimalistVisuals());
        }
        protected override void Draw(ref PlayerDrawSet drawInfo) {
            var p = drawInfo.drawPlayer.GetModPlayer<ParryPlayer>();
            PlayerDrawLayers.HeldItem.Hide();
            if (p.IsUsingMinimalistVisuals()) {
                Texture2D icon = ModContent.Request<Texture2D>("ParryBlockEtc/ParryShieldIcon").Value; 
                if (icon == null) return;
                float hover = p.WeaponRules.MinimalistHover ? (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f) * 2f : 0f;
                Vector2 dPos = (drawInfo.Position + (drawInfo.drawPlayer.Center - drawInfo.drawPlayer.position) - Main.screenPosition).ToPoint().ToVector2() + new Vector2(0, hover - p.WeaponRules.MinimalistYOffset);
                float pulse = p.WeaponRules.MinimalistPulse ? ((float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f) + 1f) / 2f : 0.5f;
                drawInfo.DrawDataCache.Add(new DrawData(icon, dPos, null, Color.White * MathHelper.Lerp(p.WeaponRules.MinimalistOpacityMin, p.WeaponRules.MinimalistOpacityMax, pulse), 0f, icon.Size() / 2f, p.WeaponRules.MinimalistPulse ? 1.0f + (pulse * 0.1f) : 1.0f, SpriteEffects.None, 0));
                return;
            }
            p.GetShieldParryMetrics(drawInfo, out Texture2D t, out Rectangle s, out Vector2 d, out float r, out Vector2 o, out SpriteEffects e);
            if (t != null) {
                drawInfo.DrawDataCache.Add(new DrawData(t, d, s, Lighting.GetColor(drawInfo.drawPlayer.Center.ToTileCoordinates()), r, o, 1f, e, 0));
            }
        }
    }
}