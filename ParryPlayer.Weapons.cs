using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using System.Linq;
namespace ParryBlockEtc
{
    public partial class ParryPlayer : ModPlayer
    {
        private static HashSet<int> preloadedSpearProjectiles;
        private static HashSet<int> preloadedToolProjectiles;
        public override void Unload()
        {
            preloadedSpearProjectiles = null;
            preloadedToolProjectiles = null;
        }
        internal void PreloadSpearTexture(Item item)
        {
            preloadedSpearProjectiles ??= new HashSet<int>();
            if (Main.netMode == NetmodeID.Server || item == null || item.IsAir || item.shoot <= ProjectileID.None || !ItemID.Sets.Spears[item.type]) return;
            if (preloadedSpearProjectiles.Contains(item.shoot)) return;
            if (item.shoot < ProjectileID.Count)
            {
                ModContent.Request<Texture2D>($"Terraria/Images/Projectile_{item.shoot}");
            }
            else
            {
                var modProj = ModContent.GetModProjectile(item.shoot);
                if (modProj != null)
                {
                    ModContent.Request<Texture2D>(modProj.Texture);
                }
            }
            preloadedSpearProjectiles.Add(item.shoot);
        }
        internal void PreloadChanneledToolTexture(Item item)
        {
            preloadedToolProjectiles ??= new HashSet<int>();
            if (Main.netMode == NetmodeID.Server || item == null || item.IsAir || item.shoot <= ProjectileID.None || !IsChanneledTool(item)) return;
            if (preloadedToolProjectiles.Contains(item.shoot)) return;
            if (item.shoot < ProjectileID.Count)
            {
                ModContent.Request<Texture2D>($"Terraria/Images/Projectile_{item.shoot}");
            }
            else
            {
                var modProj = ModContent.GetModProjectile(item.shoot);
                if (modProj != null)
                {
                    ModContent.Request<Texture2D>(modProj.Texture);
                }
            }
            preloadedToolProjectiles.Add(item.shoot);
        }
        public bool IsSummoningStaff()
        {
            Item heldItem = Player.HeldItem;
            return heldItem != null && !heldItem.IsAir && heldItem.DamageType.CountsAsClass(DamageClass.Summon) && !ProjectileID.Sets.IsAWhip[heldItem.shoot];
        }
        internal bool IsAimForwardWeapon(Item item)
        {
            if (item == null || item.IsAir) return false;
            if (item.type == ItemID.LaserDrill) return true;
            if (item.type is ItemID.JoustingLance or ItemID.ShadowJoustingLance or ItemID.HallowJoustingLance) return true;
            return IsChanneledTool(item);
        }
        private bool IsChanneledTool(Item item)
        {
            if (item == null || item.IsAir) return false;
            return item.type is ItemID.CobaltDrill or ItemID.PalladiumDrill or ItemID.MythrilDrill or ItemID.OrichalcumDrill or ItemID.AdamantiteDrill or ItemID.TitaniumDrill or ItemID.ChlorophyteDrill or ItemID.Drax or ItemID.VortexDrill or ItemID.NebulaDrill or ItemID.SolarFlareDrill or ItemID.StardustDrill or ItemID.LaserDrill or ItemID.SawtoothShark or ItemID.CobaltChainsaw or ItemID.PalladiumChainsaw or ItemID.MythrilChainsaw or ItemID.OrichalcumChainsaw or ItemID.AdamantiteChainsaw or ItemID.TitaniumChainsaw or ItemID.ChlorophyteChainsaw or ItemID.ButchersChainsaw or ItemID.ChlorophyteJackhammer;
        }
        public bool IsSpecialStanceWeapon()
        {
            Item heldItem = Player.HeldItem;
            if (heldItem == null || heldItem.IsAir) return false;
            if (ModLoader.TryGetMod("CalamityMod", out var calamityMod) && heldItem.type == calamityMod.Find<ModItem>("Murasama").Type) return true;
            if (heldItem.DamageType.CountsAsClass(DamageClass.Magic)) return true;
            if (heldItem.shoot > ProjectileID.None)
            {
                var projDefaults = ContentSamples.ProjectilesByType[heldItem.shoot];
                if (projDefaults.aiStyle is ProjAIStyleID.Yoyo or ProjAIStyleID.Flail || projDefaults.type == ProjectileID.Flairon) return true;
            }
            return IsSummoningStaff();
        }
        public bool IsHoldingParryableWeapon()
        {
            Item heldItem = Player.HeldItem;
            if (heldItem == null || heldItem.IsAir) return false;
            foreach (var blockedItem in WeaponRules.Blacklist)
            {
                if (blockedItem.Type == heldItem.type) return false;
            }
            foreach (var allowedItem in WeaponRules.Whitelist)
            {
                if (allowedItem.Type == heldItem.type) return true;
            }
            foreach (var overrideDef in WeaponRules.StyleOverrides)
            {
                if (overrideDef.Item.Type == heldItem.type) return true;
            }
            if (WeaponRules.ForbidPickaxes && heldItem.pick > 0) return false;
            if (WeaponRules.ForbidAxes && heldItem.axe > 0) return false;
            if (WeaponRules.ForbidHammers && heldItem.hammer > 0) return false;
            if (WeaponRules.RestrictToMeleeOnly)
            {
                bool isMelee = heldItem.DamageType.CountsAsClass(DamageClass.Melee);
                bool isTrueMelee = false;
                if (ModLoader.TryGetMod("CalamityMod", out Mod calamityMod))
                {
                    if (calamityMod.TryFind<DamageClass>("TrueMelee", out var trueMeleeDamageClass))
                    {
                        isTrueMelee = heldItem.DamageType.CountsAsClass(trueMeleeDamageClass);
                    }
                }
                if (!isMelee && !isTrueMelee)
                {
                    return false;
                }
            }
            else 
            {
                if (heldItem.DamageType.CountsAsClass(DamageClass.Magic) && !WeaponRules.AllowMagicToParry) return false;
                if (heldItem.DamageType.CountsAsClass(DamageClass.Ranged) && !WeaponRules.AllowRangedToParry) return false;
                if (heldItem.DamageType.CountsAsClass(DamageClass.Summon))
                {
                     bool isWhip = heldItem.shoot > ProjectileID.None && ProjectileID.Sets.IsAWhip[heldItem.shoot];
                     if (isWhip)
                     {
                         if (!WeaponRules.AllowWhipsToParry) return false;
                     }
                     else
                     {
                         if (!WeaponRules.AllowSummonStaffsToParry) return false;
                     }
                }
            }
            int[] explosives = { ItemID.Bomb, ItemID.Dynamite, ItemID.Grenade, ItemID.StickyBomb, ItemID.BouncyBomb, ItemID.ScarabBomb };
            if (explosives.Contains(heldItem.type)) return false;
            int[] launchers = { ItemID.Cannon, ItemID.BunnyCannon, ItemID.SnowballLauncher };
            if (launchers.Contains(heldItem.type)) return false;
            return (heldItem.damage > 0) || (heldItem.pick > 0 || heldItem.axe > 0 || heldItem.hammer > 0);
        }
        public void GetParryMetrics(PlayerDrawSet? drawInfo, out Texture2D texture, out Rectangle finalSourceRect, out Vector2 finalDrawPosition, out float finalDrawRotation, 
                                     out Vector2 finalDrawOrigin, out float finalDrawScale, out SpriteEffects finalDrawEffects, 
                                     Vector2 animationOffset = default)
        {
            if (useShieldVisual || specialStanceType == 1 || specialStanceType == 2)
            {
                texture = null;
                finalSourceRect = Rectangle.Empty;
                finalDrawPosition = Vector2.Zero;
                finalDrawRotation = 0f;
                finalDrawOrigin = Vector2.Zero;
                finalDrawScale = 0f;
                finalDrawEffects = SpriteEffects.None;
                return;
            }
            Item heldItem = Player.HeldItem;
            bool isArkhalisType = heldItem.type == ItemID.Terragrim || heldItem.type == ItemID.Arkhalis;
            bool forceInventorySprite = isArkhalisType;
            bool isChanneledTool = IsChanneledTool(heldItem);
            bool isSpear = ItemID.Sets.Spears[heldItem.type];
            bool isJoustingLance = heldItem.type is ItemID.JoustingLance or ItemID.ShadowJoustingLance or ItemID.HallowJoustingLance;
            bool isBowType = heldItem.useAmmo == AmmoID.Arrow;
            bool isScourge = heldItem.type == ItemID.ScourgeoftheCorruptor;
            bool isThrownDagger = false, isThrownWideBlade = false;
            bool isShadowflameKnife = heldItem.type == ItemID.ShadowFlameKnife;
            bool isWhip = heldItem.shoot > ProjectileID.None && ProjectileID.Sets.IsAWhip[heldItem.shoot];
            bool isAnchor = heldItem.type == ItemID.Anchor;
            if (!isShadowflameKnife && !forceInventorySprite && heldItem.shoot > ProjectileID.None)
            {
                if (ContentSamples.ProjectilesByType[heldItem.shoot].aiStyle == ProjAIStyleID.ThrownProjectile)
                {
                    Texture2D itemTexture = TextureAssets.Item[heldItem.type].Value;
                    if (itemTexture.Height > itemTexture.Width * 1.2f) isThrownDagger = true;
                    else isThrownWideBlade = true;
                }
            }
            bool useProjectileSprite = (isSpear || isChanneledTool || isJoustingLance) && heldItem.shoot > ProjectileID.None && !forceInventorySprite && heldItem.type != ItemID.LaserDrill;
            texture = useProjectileSprite ? TextureAssets.Projectile[heldItem.shoot].Value : TextureAssets.Item[heldItem.type].Value;
            int frameCount = 1;
            if (useProjectileSprite && heldItem.shoot > ProjectileID.None && heldItem.shoot < Main.projFrames.Length)
            {
                frameCount = Main.projFrames[heldItem.shoot];
            }
            int frameHeight = texture.Height / frameCount;
            finalSourceRect = new Rectangle(0, 0, texture.Width, frameHeight);
            finalDrawScale = Player.GetAdjustedItemScale(heldItem);
            Vector2 basePlayerCenter = drawInfo.HasValue ? drawInfo.Value.drawPlayer.RotatedRelativePoint(drawInfo.Value.drawPlayer.MountedCenter) : Player.RotatedRelativePoint(Player.MountedCenter);
            Vector2 baseHandleOffsetFromPlayerCenter = Vector2.Zero;
            float baseItemRotationAngle = 0f;
            Vector2 baseDrawOrigin;
            if (useProjectileSprite) {
                if (isChanneledTool) {
                     baseHandleOffsetFromPlayerCenter = new Vector2(15f, -35f);
                     baseItemRotationAngle = MathHelper.ToRadians(45f);
                     baseDrawOrigin = new Vector2(0, frameHeight / 2f);
                } 
                else if (isJoustingLance) {
                    baseHandleOffsetFromPlayerCenter = new Vector2(14, -28);
                    baseItemRotationAngle = 0f;
                    baseDrawOrigin = new Vector2(finalSourceRect.Width * 0.2f, finalSourceRect.Height * 0.5f);
                    if (Player.direction == -1) baseDrawOrigin.X = finalSourceRect.Width - baseDrawOrigin.X;
                }
                else if(isSpear) {
                    baseHandleOffsetFromPlayerCenter = new Vector2(4, -7);
                    baseDrawOrigin = finalSourceRect.Size() / 2f;
                } else { 
                    baseDrawOrigin = Vector2.Zero; 
                }
            } else {
                if (isAnchor)
                {
                    baseDrawOrigin = new Vector2(0, texture.Height / 2f);
                }
                else if ((heldItem.DamageType.CountsAsClass(DamageClass.Melee) || forceInventorySprite) && !isSpear) 
                    baseDrawOrigin = new Vector2(0, texture.Height);
                else {
                    baseDrawOrigin = texture.Size() / 2f;
                    bool isStaff = texture.Height > texture.Width * 1.5f && (heldItem.DamageType.CountsAsClass(DamageClass.Magic) || heldItem.DamageType.CountsAsClass(DamageClass.Summon));
                    bool isAnyThrown = isThrownDagger || isThrownWideBlade || isShadowflameKnife;
                    if (isAnyThrown) baseHandleOffsetFromPlayerCenter = new Vector2(2f, -6f);
                    else if (isStaff) baseHandleOffsetFromPlayerCenter = new Vector2((heldItem.type == ItemID.SpectreStaff) ? 9f : 6f, -24f);
                    else if (isWhip)
                    {
                        baseHandleOffsetFromPlayerCenter = new Vector2(18f, -16f);
                    }
                    else if (heldItem.holdStyle == ItemHoldStyleID.HoldFront)
                    {
                        baseHandleOffsetFromPlayerCenter = new Vector2(5f, -10f);
                    }
                    else if (isBowType)
                    {
                        bool isCrossbow = heldItem.type is ItemID.CobaltRepeater or ItemID.PalladiumRepeater or ItemID.MythrilRepeater or ItemID.OrichalcumRepeater or ItemID.AdamantiteRepeater or ItemID.TitaniumRepeater or ItemID.HallowedRepeater or ItemID.ChlorophyteShotbow or ItemID.StakeLauncher;
                        if (isCrossbow) baseHandleOffsetFromPlayerCenter = new Vector2(12f, -2f);
                        else baseHandleOffsetFromPlayerCenter = new Vector2(6f, 24f);
                    }
                    else if (heldItem.useAmmo == AmmoID.Bullet || heldItem.type == ItemID.SpaceGun) baseHandleOffsetFromPlayerCenter = new Vector2(18f, -14f);
                    else baseHandleOffsetFromPlayerCenter = new Vector2(18f, -14f);
                }
                if (isScourge) baseHandleOffsetFromPlayerCenter = new Vector2(-10, 10);
            }
            float finalAngle = isJoustingLance || isBowType ? 0f : (isShadowflameKnife || isThrownDagger ? 45f : Juice.ParryAngleDegrees);
            float finalOffsetX = isJoustingLance || isShadowflameKnife ? 0f : (isBowType ? 2f : (isThrownDagger || isThrownWideBlade ? 10f : Juice.OffsetX));
            float finalOffsetY = isJoustingLance || isThrownWideBlade ? 0f : (isBowType ? -20f : (isShadowflameKnife || isThrownDagger ? 2f : Juice.OffsetY));
            finalDrawPosition = basePlayerCenter + baseHandleOffsetFromPlayerCenter * new Vector2(Player.direction, 1) + new Vector2(finalOffsetX * Player.direction, finalOffsetY) + animationOffset;
            if (isAnchor)
            {
                finalDrawRotation = MathHelper.ToRadians(-45f * Player.direction) + parryAnimationRotation;
            }
            else
            {
                finalDrawRotation = (baseItemRotationAngle + MathHelper.ToRadians(finalAngle)) * Player.direction + parryAnimationRotation;
            }
            if (overrideAngleOffset.HasValue)
            {
                finalDrawRotation += MathHelper.ToRadians(overrideAngleOffset.Value) * Player.direction;
            }
            finalDrawOrigin = baseDrawOrigin;
            if (isJoustingLance) {
                finalDrawEffects = Player.direction == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            } else {
                if (Player.direction == -1 && !isSpear) finalDrawOrigin.X = texture.Width - baseDrawOrigin.X;
                finalDrawEffects = Player.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                if (isSpear) finalDrawEffects = (Player.direction == 1) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            }
        }
        public void GetParryLine(out Vector2 start, out Vector2 end)
        {
            if (useShieldVisual || IsSpecialStanceWeapon() || IsChanneledTool(Player.HeldItem))
            {
                start = end = Vector2.Zero;
                return;
            }
            GetParryMetrics(null, out Texture2D texture, out Rectangle _, out Vector2 finalDrawPosition, out float finalDrawRotation, 
                            out Vector2 finalDrawOrigin, out float finalDrawScale, out SpriteEffects _);
            if (texture == null)
            {
                start = end = Vector2.Zero;
                return;
            }
            Rectangle sourceRectangle = texture.Bounds;
            bool isAnchor = Player.HeldItem.type == ItemID.Anchor;
            Vector2 hiltLocal, tipLocal;
            if (isAnchor)
            {
                hiltLocal = new Vector2(0, sourceRectangle.Height / 2f);
                tipLocal = new Vector2(sourceRectangle.Width, sourceRectangle.Height / 2f);
            }
            else
            {
                hiltLocal = new Vector2(0, sourceRectangle.Height);
                tipLocal = new Vector2(sourceRectangle.Width, 0);
            }
            if (Player.direction == -1)
            {
                hiltLocal.X = sourceRectangle.Width - hiltLocal.X;
                tipLocal.X = sourceRectangle.Width - tipLocal.X;
            }
            start = finalDrawPosition + (hiltLocal - finalDrawOrigin).RotatedBy(finalDrawRotation) * finalDrawScale;
            end = finalDrawPosition + (tipLocal - finalDrawOrigin).RotatedBy(finalDrawRotation) * finalDrawScale;
        }
    }
}