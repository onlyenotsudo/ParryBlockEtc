using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ParryBlockEtc.Configs;
namespace ParryBlockEtc
{
    public partial class ParryPlayer : ModPlayer
    {
        public static readonly Vector2 ShoulderOffset = new Vector2(-8, 0);
        private const float WeaponRotationCompensation = MathHelper.PiOver4;
        private const float DepthOffsetPixels = 4f;
        public void UpdateAimableParryLogic()
        {
            Vector2 shoulderPosition = Player.MountedCenter + new Vector2(ShoulderOffset.X * Player.direction, ShoulderOffset.Y);
            float rotationOffset = MathHelper.ToRadians(Juice.ParryAngleDegrees) * -Player.direction;
            if (overrideAngleOffset.HasValue) rotationOffset += MathHelper.ToRadians(overrideAngleOffset.Value) * -Player.direction;
            float angleToMouse = (Main.MouseWorld - shoulderPosition).ToRotation();
            float angleToPassToAPI = angleToMouse - MathHelper.PiOver2 + rotationOffset;
            if (useShieldVisual) { netArmRotation = angleToPassToAPI; return; }
            bool isChanneledTool = IsChanneledTool(Player.HeldItem);
            bool useStandardAim = (specialStanceType == 5) || (specialStanceType == 7) || (specialStanceType != 6 && CoreMechanics.ParryStyle == ParryStyleChoice.StandardAim && !isChanneledTool);
            if (useStandardAim) angleToPassToAPI += MathHelper.PiOver2 * Player.direction;
            netArmRotation = angleToPassToAPI;
            if (Debug.ShowParryHitbox)
            {
                Dust.NewDustPerfect(shoulderPosition, DustID.RedTorch, Vector2.Zero, 0, default, 1f).noGravity = true;
                Dust.NewDustPerfect(Player.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, netArmRotation), DustID.YellowTorch, Vector2.Zero, 0, default, 1f).noGravity = true;
            }
        }
        public void GetAimableParryLine(out Vector2 start, out Vector2 end)
        {
            _tempDrawData.Clear();
            _tempDust.Clear();
            _tempGore.Clear();
            _tempDrawSet.BoringSetup(Player, _tempDrawData, _tempDust, _tempGore, Player.position, 0f, Player.fullRotation, Player.fullRotationOrigin);
            if (useShieldVisual)
            {
                GetShieldParryMetrics(_tempDrawSet, out Texture2D sTex, out Rectangle sRect, out Vector2 dPos, out float sRot, out Vector2 sOrig, out SpriteEffects sEff);
                if (sTex == null) { start = end = Vector2.Zero; return; }
                Vector2 worldPos = dPos + Main.screenPosition;
                float length = ShieldConfig.ShieldHitboxLength;
                Vector2 localStart = new Vector2(ShieldConfig.ShieldHitboxOffsetX * Player.direction, ShieldConfig.ShieldHitboxOffsetY - (length / 2f));
                Vector2 localEnd = new Vector2(ShieldConfig.ShieldHitboxOffsetX * Player.direction, ShieldConfig.ShieldHitboxOffsetY + (length / 2f));
                start = worldPos + localStart.RotatedBy(sRot);
                end = worldPos + localEnd.RotatedBy(sRot);
                return;
            }
            GetAimableParryMetrics(_tempDrawSet, out Texture2D texture, out Rectangle finalSourceRect, out Vector2 finalDrawPosition, out float finalDrawRotation,
                                   out Vector2 finalDrawOrigin, out float finalDrawScale, out SpriteEffects finalDrawEffects);
            if (texture == null) { start = end = Vector2.Zero; return; }
            Vector2 hiltLocal, tipLocal;
            if (ItemID.Sets.Spears[Player.HeldItem.type]) { hiltLocal = new Vector2(texture.Width, texture.Height); tipLocal = Vector2.Zero; }
            else if (Player.HeldItem.type is ItemID.JoustingLance or ItemID.ShadowJoustingLance or ItemID.HallowJoustingLance) { hiltLocal = new Vector2(finalSourceRect.Width, finalSourceRect.Height); tipLocal = Vector2.Zero; }
            else if (Player.HeldItem.type == ItemID.LaserDrill || Player.HeldItem.type == ItemID.Anchor) { hiltLocal = new Vector2(0, finalSourceRect.Height / 2f); tipLocal = new Vector2(finalSourceRect.Width, finalSourceRect.Height / 2f); }
            else if (IsChanneledTool(Player.HeldItem)) { hiltLocal = new Vector2(finalSourceRect.Width / 2f, finalSourceRect.Height); tipLocal = new Vector2(finalSourceRect.Width / 2f, 0); }
            else { hiltLocal = new Vector2(0, finalSourceRect.Height); tipLocal = new Vector2(finalSourceRect.Width, 0); }
            if (finalDrawEffects.HasFlag(SpriteEffects.FlipHorizontally)) { hiltLocal.X = finalSourceRect.Width - hiltLocal.X; tipLocal.X = finalSourceRect.Width - tipLocal.X; }
            if (finalDrawEffects.HasFlag(SpriteEffects.FlipVertically)) { hiltLocal.Y = finalSourceRect.Height - hiltLocal.Y; tipLocal.Y = finalSourceRect.Height - tipLocal.Y; }
            start = finalDrawPosition + (hiltLocal - finalDrawOrigin).RotatedBy(finalDrawRotation) * finalDrawScale;
            end = finalDrawPosition + (tipLocal - finalDrawOrigin).RotatedBy(finalDrawRotation) * finalDrawScale;
        }
        public void GetAimableParryMetrics(PlayerDrawSet drawInfo, out Texture2D texture, out Rectangle finalSourceRect, out Vector2 finalDrawPosition, out float finalDrawRotation, out Vector2 finalDrawOrigin, out float finalDrawScale, out SpriteEffects finalDrawEffects)
        {
            texture = null; finalSourceRect = Rectangle.Empty; finalDrawPosition = Vector2.Zero; finalDrawRotation = 0f; finalDrawOrigin = Vector2.Zero; finalDrawScale = 0f; finalDrawEffects = SpriteEffects.None;
            if (useShieldVisual) return;
            Item heldItem = Player.HeldItem;
            bool isChanneledTool = IsChanneledTool(heldItem);
            finalDrawScale = Player.GetAdjustedItemScale(heldItem);
            float armRotation = drawInfo.compositeFrontArmRotation;
            float visualAimingAngle = armRotation + MathHelper.PiOver2;
            bool isSpear = ItemID.Sets.Spears[heldItem.type] && heldItem.shoot > ProjectileID.None;
            bool isJoustingLance = heldItem.type is ItemID.JoustingLance or ItemID.ShadowJoustingLance or ItemID.HallowJoustingLance;
            bool isLaserDrill = heldItem.type == ItemID.LaserDrill;
            bool isAnchor = heldItem.type == ItemID.Anchor;
            bool isArkhalisType = heldItem.type == ItemID.Terragrim || heldItem.type == ItemID.Arkhalis;
            int frameCount = 1;
            bool useProjectileSprite = (isSpear || isJoustingLance || isChanneledTool) && !isLaserDrill && !isArkhalisType;
            if (useProjectileSprite)
            {
                texture = TextureAssets.Projectile[heldItem.shoot].Value;
                if (heldItem.shoot < Main.projFrames.Length)
                {
                    frameCount = Main.projFrames[heldItem.shoot];
                }
            }
            else
            {
                texture = TextureAssets.Item[heldItem.type].Value;
            }
            int frameHeight = texture.Height / frameCount;
            finalSourceRect = new Rectangle(0, 0, texture.Width, frameHeight);
            if (isSpear)
            {
                finalDrawOrigin = finalSourceRect.Size() / 2f;
            }
            else if (isJoustingLance)
            {
                Vector2 pixelOffset;
                bool useThrustAim = CoreMechanics.ParryStyle == ParryStyleChoice.ThrustAim;
                if (specialStanceType == 6) useThrustAim = true;
                if (specialStanceType == 5 || specialStanceType == 7) useThrustAim = false;
                if (useThrustAim) pixelOffset = new Vector2(-8, -8);
                else pixelOffset = new Vector2(-8, -4);
                Vector2 baseOrigin = new Vector2(finalSourceRect.Width, finalSourceRect.Height);
                finalDrawOrigin = baseOrigin + pixelOffset;
            }
            else if (isLaserDrill)
            {
                finalDrawOrigin = new Vector2(10f, 14f);
            }
            else if (isChanneledTool)
            {
                finalDrawOrigin = new Vector2(finalSourceRect.Width / 2f, finalSourceRect.Height - 4f);
            }
            else if (isAnchor)
            {
                finalDrawOrigin = new Vector2(0, texture.Height / 2f);
            }
            else
            {
                finalDrawOrigin = new Vector2(0, texture.Height);
            }
            finalDrawPosition = Player.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, armRotation);
            Vector2 subPixelOffset = drawInfo.Position - drawInfo.drawPlayer.position;
            finalDrawPosition += subPixelOffset;
            bool useStandardOrBroadside = CoreMechanics.ParryStyle == ParryStyleChoice.StandardAim || CoreMechanics.ParryStyle == ParryStyleChoice.BroadsideBlock;
            if (specialStanceType == 5 || specialStanceType == 7) useStandardOrBroadside = true;
            if (specialStanceType == 6) useStandardOrBroadside = false;
            if (useStandardOrBroadside)
            {
                Vector2 offsetDirection = (visualAimingAngle + MathHelper.PiOver2).ToRotationVector2();
                float effectiveDepth = DepthOffsetPixels;
                if (Player.direction == -1) { effectiveDepth *= -1f; }
                Vector2 depthOffset = offsetDirection * effectiveDepth;
                finalDrawPosition += depthOffset;
            }
            bool useThrust = CoreMechanics.ParryStyle == ParryStyleChoice.ThrustAim;
            if (specialStanceType == 6) useThrust = true;
            if (specialStanceType == 5 || specialStanceType == 7) useThrust = false;
            if (useThrust && !isJoustingLance && !isChanneledTool)
            {
                Vector2 offsetDirection = visualAimingAngle.ToRotationVector2();
                float sinkAmount = (DepthOffsetPixels * 2f) - 2f;
                Vector2 depthOffset = -offsetDirection * sinkAmount;
                finalDrawPosition += depthOffset;
            }
            finalDrawEffects = SpriteEffects.None;
            if (isSpear)
            {
                float desiredWorldAngle = visualAimingAngle + MathHelper.PiOver2;
                const float spearSpriteInitialAngle = 3 * MathHelper.Pi / 4f;
                finalDrawRotation = desiredWorldAngle - spearSpriteInitialAngle;
                if (Player.direction == 1) finalDrawEffects = SpriteEffects.FlipHorizontally;
                else
                {
                    finalDrawEffects = SpriteEffects.None;
                    finalDrawRotation += MathHelper.Pi + MathHelper.PiOver2;
                }
            }
            else if (isJoustingLance)
            {
                bool useThrustAim = CoreMechanics.ParryStyle == ParryStyleChoice.ThrustAim;
                if (specialStanceType == 6) useThrustAim = true;
                if (specialStanceType == 5 || specialStanceType == 7) useThrustAim = false;
                if (useThrustAim)
                {
                    const float lanceSpriteInitialAngle = 3 * MathHelper.Pi / 4f;
                    finalDrawRotation = visualAimingAngle - lanceSpriteInitialAngle + MathHelper.Pi;
                    if (Player.direction == -1)
                    {
                        finalDrawEffects = SpriteEffects.FlipHorizontally;
                        finalDrawOrigin.X = finalSourceRect.Width - finalDrawOrigin.X;
                        finalDrawRotation += MathHelper.PiOver2;
                    }
                }
                else
                {
                    finalDrawRotation = armRotation - (5 * MathHelper.Pi / 4f);
                    if (Player.direction == -1)
                    {
                        finalDrawEffects = SpriteEffects.FlipHorizontally;
                        finalDrawOrigin.X = finalSourceRect.Width - finalDrawOrigin.X;
                        finalDrawRotation += MathHelper.PiOver2;
                    }
                }
            }
            else if (isLaserDrill)
            {
                finalDrawRotation = visualAimingAngle;
                if (Player.direction == -1)
                {
                    finalDrawRotation += MathHelper.Pi;
                    finalDrawOrigin.X = finalSourceRect.Width - finalDrawOrigin.X;
                    finalDrawEffects = SpriteEffects.FlipHorizontally;
                }
            }
            else if (isChanneledTool)
            {
                finalDrawRotation = visualAimingAngle + MathHelper.PiOver2;
                if (Player.direction == -1) finalDrawEffects = SpriteEffects.FlipHorizontally;
            }
            else
            {
                if (isAnchor)
                {
                    if (Player.direction == 1) finalDrawRotation = armRotation;
                    else finalDrawRotation = armRotation + MathHelper.PiOver2;
                }
                else
                {
                    finalDrawRotation = armRotation + WeaponRotationCompensation;
                }
                if (Player.direction == -1)
                {
                    finalDrawRotation += MathHelper.Pi;
                    finalDrawRotation -= MathHelper.PiOver2;
                    finalDrawRotation += MathHelper.Pi;
                    finalDrawOrigin.X = texture.Width;
                    finalDrawEffects = SpriteEffects.FlipHorizontally;
                }
            }
            if (useThrust && !isChanneledTool)
            {
                finalDrawRotation += MathHelper.PiOver2 * Player.direction;
            }
            finalDrawRotation += parryAnimationRotation;
        }
    }
}