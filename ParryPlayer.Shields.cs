using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Default;
using ParryBlockEtc.Configs;
namespace ParryBlockEtc
{
    public partial class ParryPlayer : ModPlayer
    {
        public ShieldConfig ShieldConfig => config.Shield;
        public bool HasEquippedShield()
        {
            if (Player == null) return false;
            for (int i = 3; i <= 9; i++)
            {
                if (Player.armor[i].shieldSlot > 0) return true;
            }
            if (Player.extraAccessorySlots > 0)
            {
                for (int i = 18; i < 18 + Player.extraAccessorySlots; i++)
                {
                    if (Player.armor[i].shieldSlot > 0) return true;
                }
            }
            if (Player.TryGetModPlayer<ModAccessorySlotPlayer>(out var modSlotPlayer))
            {
                var loader = LoaderManager.Get<AccessorySlotLoader>();
                if (loader == null) return false;
                for (int i = 0; i < modSlotPlayer.SlotCount; i++)
                {
                    if (!loader.ModdedIsItemSlotUnlockedAndUsable(i, Player))
                        continue;
                    var slot = loader.Get(i, Player);
                    if (slot != null && slot.FunctionalItem != null && !slot.FunctionalItem.IsAir && slot.FunctionalItem.shieldSlot > 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public void GetShieldParryMetrics(PlayerDrawSet drawInfo, out Texture2D texture, out Rectangle sourceRect, out Vector2 drawPos, out float rotation, out Vector2 origin, out SpriteEffects effects)
        {
            texture = null; sourceRect = Rectangle.Empty; drawPos = Vector2.Zero; rotation = 0f; origin = Vector2.Zero; effects = SpriteEffects.None;
            if (Player == null) return;
            int functionalShieldId = 0;
            int vanityShieldId = 0;
            for (int i = 3; i < 8 + Player.extraAccessorySlots; i++)
            {
                if (!Player.armor[i].IsAir && Player.armor[i].shieldSlot > 0)
                    functionalShieldId = Player.armor[i].shieldSlot;
            }
            for (int i = 13; i < 18 + Player.extraAccessorySlots; i++)
            {
                if (!Player.armor[i].IsAir && Player.armor[i].shieldSlot > 0)
                    vanityShieldId = Player.armor[i].shieldSlot;
            }
            if (Player.TryGetModPlayer<ModAccessorySlotPlayer>(out var modSlotPlayer))
            {
                var loader = LoaderManager.Get<AccessorySlotLoader>();
                if (loader != null)
                {
                    for (int i = 0; i < modSlotPlayer.SlotCount; i++)
                    {
                        if (!loader.ModdedIsItemSlotUnlockedAndUsable(i, Player))
                            continue;
                        var slot = loader.Get(i, Player);
                        if (slot != null)
                        {
                            if (slot.FunctionalItem != null && !slot.FunctionalItem.IsAir && slot.FunctionalItem.shieldSlot > 0)
                                functionalShieldId = slot.FunctionalItem.shieldSlot;
                            if (slot.VanityItem != null && !slot.VanityItem.IsAir && slot.VanityItem.shieldSlot > 0)
                                vanityShieldId = slot.VanityItem.shieldSlot;
                        }
                    }
                }
            }
            int shieldID = (vanityShieldId > 0) ? vanityShieldId : functionalShieldId;
            if (shieldID <= 0 || shieldID >= TextureAssets.AccShield.Length) return;
            texture = TextureAssets.AccShield[shieldID].Value;
            int frameHeight = texture.Height / 20;
            sourceRect = new Rectangle(0, 0, texture.Width, frameHeight);
            float gripX = 26f;
            float gripY = 32f;
            Vector2 handWorldPos = Player.GetBackHandPosition(Player.CompositeArmStretchAmount.Full, netArmRotation);
            Vector2 offsetFromPlayerRoot = handWorldPos - Player.position;
            Vector2 finalWorldPos = drawInfo.Position + offsetFromPlayerRoot;
            drawPos = (finalWorldPos - Main.screenPosition).ToPoint().ToVector2();
            rotation = netArmRotation + MathHelper.PiOver2;
            if (Player.direction == 1)
            {
                effects = SpriteEffects.None;
                origin = new Vector2(gripX, gripY);
            }
            else
            {
                effects = SpriteEffects.FlipHorizontally;
                origin = new Vector2(sourceRect.Width - gripX, gripY);
                rotation += MathHelper.Pi;
            }
            Vector2 configOffset = new Vector2(ShieldConfig.ShieldOffsetX * Player.direction, ShieldConfig.ShieldOffsetY).RotatedBy(rotation);
            drawPos += configOffset.ToPoint().ToVector2();
            rotation += parryAnimationRotation;
        }
    }
}