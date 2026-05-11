using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.Audio;
using Terraria.ID;
using Microsoft.Xna.Framework;
using System.Linq;
using System.Collections.Generic;
using Terraria.GameContent;
using Terraria.Localization;
using ParryBlockEtc.Configs;
using ParryBlockEtc.Buffs;
namespace ParryBlockEtc
{
    public partial class ParryPlayer : ModPlayer
    {
        public override void ProcessTriggers(TriggersSet t)
        {
            if (HitstopSystem.IsActive) return;
            bool isBrokenStance = Player.HasBuff(ModContent.BuffType<BrokenStanceDebuff>());
            bool holdingReflect = ParryKeybinds.ReflectStance.Current;
            bool isMouseItemBusy = !Main.mouseItem.IsAir;
            Item heldItem = Player.HeldItem;
            bool weaponParryable = IsHoldingParryableWeapon();
            bool shieldEquipped = HasEquippedShield();
            bool shieldPotentiallyUsable = false;
            if (ShieldConfig.AllowShieldParry)
            {
                bool isPick = heldItem.pick > 0;
                bool isAxe = heldItem.axe > 0;
                bool isHammer = heldItem.hammer > 0;
                bool isWhip = heldItem.shoot > ProjectileID.None && ProjectileID.Sets.IsAWhip[heldItem.shoot];
                bool isStaff = !heldItem.IsAir && heldItem.DamageType.CountsAsClass(DamageClass.Summon) && !isWhip;
                bool isDamageDealer = !heldItem.IsAir && heldItem.damage > 0;
                if (isPick) shieldPotentiallyUsable = ShieldConfig.AllowShieldWithPickaxe;
                else if (isAxe) shieldPotentiallyUsable = ShieldConfig.AllowShieldWithAxe;
                else if (isHammer) shieldPotentiallyUsable = ShieldConfig.AllowShieldWithHammer;
                else if (isWhip) shieldPotentiallyUsable = ShieldConfig.AllowShieldWithWhip;
                else if (isStaff) shieldPotentiallyUsable = ShieldConfig.AllowShieldWithSummonStaff;
                else if (isDamageDealer) shieldPotentiallyUsable = true;
                else if (ShieldConfig.AllowParryWithoutWeapon) shieldPotentiallyUsable = true;
            }
            bool shieldAvailable = shieldPotentiallyUsable && shieldEquipped;
            bool canUseWeapon = weaponParryable && !ShieldConfig.EnableShieldParryOnly;
            bool canAction = canUseWeapon || shieldAvailable;
            bool mainKeyJustPressed = ParryKeybinds.Parry.JustPressed;
            bool shieldKeyJustPressed = ParryKeybinds.ShieldParry.JustPressed;
            bool overInteractable = false;
            Vector2 mouseWorld = Main.MouseWorld;
            Point mousePoint = mouseWorld.ToPoint();
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (n.active && (n.townNPC || n.type == NPCID.SkeletonMerchant || n.type == NPCID.OldMan || n.type == NPCID.TravellingMerchant) && n.Hitbox.Contains(mousePoint))
                {
                    overInteractable = true;
                    break;
                }
            }
            if (!overInteractable)
            {
                Point p = mouseWorld.ToTileCoordinates();
                if (WorldGen.InWorld(p.X, p.Y))
                {
                    Tile tile = Framing.GetTileSafely(p.X, p.Y);
                    if (tile.HasTile)
                    {
                        if (TileID.Sets.HasOutlines[tile.TileType] ||
                            Main.tileContainer[tile.TileType] ||
                            Main.tileSign[tile.TileType] ||
                            tile.TileType == TileID.ClosedDoor ||
                            tile.TileType == TileID.OpenDoor ||
                            tile.TileType == TileID.Torches ||
                            tile.TileType == TileID.Lever ||
                            tile.TileType == TileID.Switches)
                        {
                            overInteractable = true;
                        }
                    }
                }
            }
            bool isInteracting = Player.mouseInterface || overInteractable || Main.SmartInteractNPC != -1 || Main.SmartInteractTileCoords.Count > 0 || Player.cursorItemIconEnabled;
            if (isInDefensiveStance)
            {
                isInteracting = false;
            }
            if (CoreMechanics.InteractionSafetyForceDisable)
            {
                isInteracting = false;
            }
            else if (CoreMechanics.InteractionSafetyAutoDisable)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC n = Main.npc[i];
                    if (n.active && !n.friendly && n.damage > 0 && (n.boss || n.Distance(Player.Center) <= 1500f))
                    {
                        isInteracting = false;
                        break;
                    }
                }
            }
            if (!isInteracting && !isMouseItemBusy)
            {
                if (shieldKeyJustPressed || (mainKeyJustPressed && ShieldConfig.EnableShieldParryOnly))
                {
                    if (shieldPotentiallyUsable && !shieldEquipped)
                    {
                        CombatText.NewText(Player.getRect(), Color.Orange, Language.GetTextValue("Mods.ParryBlockEtc.CombatText.ShieldRequired"), true);
                        return;
                    }
                }
            }
            if (isInteracting || isBrokenStance || isMouseItemBusy)
                canAction = false;
            if (holdingReflect && canAction)
            {
                isInDefensiveStance = true;
                isReflectStanceActive = true;
                parryWindowTimer = 0;
                reflectStanceManaAccumulator = 0f;
                if (shieldAvailable && ShieldConfig.EnableShieldParryOnly) useShieldVisual = true;
                else if (canUseWeapon) useShieldVisual = false;
                else useShieldVisual = shieldAvailable;
            }
            else
            {
                if (!ParryKeybinds.Parry.Current && !ParryKeybinds.ShieldParry.Current) isReflectStanceActive = false;
            }
            if ((mainKeyJustPressed || shieldKeyJustPressed) && canAction)
            {
                if (parryCooldownTimer <= 0)
                {
                    if (shieldKeyJustPressed) useShieldVisual = true;
                    else if (ShieldConfig.EnableShieldParryOnly) useShieldVisual = true;
                    else if (canUseWeapon) useShieldVisual = false;
                    else useShieldVisual = shieldAvailable;
                    int manaCost = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldManaCost : CoreMechanics.ManaCost;
                    bool hasEnoughMana = Player.statMana >= manaCost;
                    bool enterStance = hasEnoughMana || CoreMechanics.AllowStanceWithoutMana;
                    bool activeParry = hasEnoughMana;
                    if (!hasEnoughMana)
                    {
                        CombatText.NewText(Player.getRect(), CombatText.HealMana, Language.GetTextValue("Mods.ParryBlockEtc.CombatText.NoMana"), true);
                        SoundEngine.PlaySound(SoundID.Item48, Player.position);
                    }
                    if (enterStance)
                    {
                        isInDefensiveStance = true;
                        successfulParryInCurrentWindow = false;
                        if (activeParry)
                        {
                            int window = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldParryWindow : Timings.ParryWindow;
                            int cooldown = (useShieldVisual && !ShieldConfig.UseWeaponConfigs) ? ShieldConfig.ShieldParryCooldown : Timings.ParryCooldown;
                            parryWindowTimer = window;
                            parryCooldownTimer = cooldown;
                            parrySafetyTimer = 15;
                            Player.AddBuff(ModContent.BuffType<ParryCooldownDebuff>(), parryCooldownTimer);
                            Player.statMana -= manaCost;
                            Player.manaRegenDelay = (int)Player.maxRegenDelay;
                            if (useShieldVisual && !ShieldConfig.UseWeaponConfigs)
                            {
                                string shieldSound = ShieldConfig.ShieldParrySound;
                                if (!string.IsNullOrWhiteSpace(shieldSound))
                                {
                                    SoundEngine.PlaySound(new SoundStyle(shieldSound.Contains('/') ? shieldSound : "Terraria/Sounds/" + shieldSound), Player.position);
                                }
                            }
                            else
                            {
                                string soundIdentifier = Juice.EnterStanceSoundIdentifier;
                                if (soundIdentifier == "WEAPON_SOUND")
                                {
                                    if (!heldItem.IsAir && !heldItem.channel) SoundEngine.PlaySound(heldItem.UseSound, Player.position);
                                }
                                else if (!string.IsNullOrWhiteSpace(soundIdentifier))
                                {
                                    SoundEngine.PlaySound(new SoundStyle(soundIdentifier.Contains('/') ? soundIdentifier : "Terraria/Sounds/" + soundIdentifier), Player.position);
                                }
                            }
                        }
                    }
                }
            }
            else if ((!ParryKeybinds.Parry.Current && !ParryKeybinds.ShieldParry.Current && !holdingReflect) || !canAction)
            {
                isInDefensiveStance = false;
                isReflectStanceActive = false;
            }
            if (_wasInStanceLastFrame && !isInDefensiveStance)
            {
                if (Combo.EnableComboSystem && Combo.LossOnWhiff && !successfulParryInCurrentWindow && comboCount > 0 && !isReflectStanceActive) ResetCombo();
                parryWindowTimer = 0;
                parrySafetyTimer = 15;
                Player.itemAnimation = 0;
                Player.itemTime = 0;
                Player.SetCompositeArmFront(enabled: false, Player.CompositeArmStretchAmount.Full, 0f);
                KillStanceProjectiles();
            }
        }
        public override void PostUpdate()
        {
            bool weaponChanged = Player.HeldItem.type != _oldHeldItem;
            bool enteredStance = isInDefensiveStance && !_wasInStanceLastFrame;
            if (weaponChanged)
            {
                PreloadSpearTexture(Player.HeldItem);
                PreloadChanneledToolTexture(Player.HeldItem);
            }
            if (weaponChanged || enteredStance)
            {
                UpdateStanceType();
                if (isInDefensiveStance && Player.whoAmI == Main.myPlayer)
                {
                    KillStanceProjectiles();
                    SpawnStanceProjectiles();
                }
            }
            if (HitstopSystem.IsActive)
            {
                Player.immuneTime++;
                if (Player.itemAnimation > 0) Player.itemAnimation++;
                if (Player.itemTime > 0) Player.itemTime++;
            }
            if (screenFlashTimer > 0) screenFlashTimer--;
            if (!HitstopSystem.IsActive)
            {
                if (parryCooldownTimer > 0) parryCooldownTimer--;
                if (parryWindowTimer > 0) parryWindowTimer--;
                if (parrySafetyTimer > 0) parrySafetyTimer--;
                if (parryImmunityTimer > 0) parryImmunityTimer--;
            }
            if (playerKnockbackDelayTimer > 0)
            {
                playerKnockbackDelayTimer--;
                if (playerKnockbackDelayTimer == 0) ApplyDelayedPlayerKnockback();
            }
            if (isInDefensiveStance)
            {
                HandleInStanceBehavior();
            }
            UpdateParrySwingAnimation();
            _oldHeldItem = Player.HeldItem.type;
            _wasInStanceLastFrame = isInDefensiveStance;
        }
        internal bool ShouldUseAimableParry()
        {
            if (useShieldVisual) return true;
            if (specialStanceType >= 1 && specialStanceType <= 4) return false;
            if (specialStanceType == 5 || specialStanceType == 6 || specialStanceType == 7) return true;
            if (specialStanceType == 8) return false;
            if (CoreMechanics.ParryStyle == ParryStyleChoice.Static) return false;
            Item heldItem = Player.HeldItem;
            bool isMelee = heldItem.DamageType.CountsAsClass(DamageClass.Melee);
            if (ParryBlockEtc.CalamityActive)
            {
                if (ModLoader.TryGetMod("CalamityMod", out Mod calamityMod))
                {
                    if (calamityMod.TryFind<DamageClass>("TrueMelee", out var trueMeleeDamageClass))
                        isMelee |= heldItem.DamageType.CountsAsClass(trueMeleeDamageClass);
                }
            }
            return isMelee;
        }
        private void UpdateStanceType()
        {
            if (Player.whoAmI != Main.myPlayer) return;
            if (!isInDefensiveStance) { specialStanceType = 0; overrideAngleOffset = null; return; }
            if (useShieldVisual)
            {
                specialStanceType = (ShieldConfig.DrawShieldMagicCircle) ? (byte)3 : (byte)0;
                return;
            }
            Item heldItem = Player.HeldItem;
            foreach (var overrideDef in WeaponRules.StyleOverrides)
            {
                if (overrideDef.Item.Type == heldItem.type)
                {
                    specialStanceType = (byte)overrideDef.Style;
                    if (overrideDef.AngleOffset != 0) overrideAngleOffset = overrideDef.AngleOffset;
                    return;
                }
            }
            if (WeaponRules.EnableGlobalStyle) { specialStanceType = (byte)WeaponRules.GlobalStyle.Style; return; }
            if (heldItem.type == ItemID.Zenith || heldItem.type == ItemID.Terragrim || heldItem.type == ItemID.Arkhalis)
            {
                specialStanceType = 0; return;
            }
            if (ParryBlockEtc.CalamityActive)
            {
                if (ModLoader.TryGetMod("CalamityMod", out Mod calamityMod) && heldItem.type == calamityMod.Find<ModItem>("Murasama").Type)
                {
                    specialStanceType = 1; return;
                }
            }
            if (heldItem.DamageType.CountsAsClass(DamageClass.Summon)) { specialStanceType = 4; return; }
            if (heldItem.DamageType.CountsAsClass(DamageClass.Magic)) { specialStanceType = 3; return; }
            if (heldItem.shoot > ProjectileID.None)
            {
                var projDefaults = ContentSamples.ProjectilesByType[heldItem.shoot];
                if (projDefaults.aiStyle is ProjAIStyleID.Yoyo or ProjAIStyleID.Flail || projDefaults.type == ProjectileID.Flairon)
                {
                    specialStanceType = 2; return;
                }
            }
            specialStanceType = 0;
        }
        public bool IsUsingMinimalistVisuals() => specialStanceType == 8;
        private void HandleInStanceBehavior()
        {
            Player.itemAnimation = 0;
            Player.itemTime = 0;
            Player.itemRotation = 0f;
            Player.reuseDelay = 0;
            Player.attackCD = 0;
            if (Player.whoAmI == Main.myPlayer)
            {
                Player.direction = (Main.MouseWorld.X > Player.Center.X ? 1 : -1);
            }
            if (IsUsingMinimalistVisuals())
            {
                Player.SetCompositeArmFront(false, Player.CompositeArmStretchAmount.None, 0f);
                Player.SetCompositeArmBack(false, Player.CompositeArmStretchAmount.None, 0f);
            }
            else if (useShieldVisual)
            {
                if (Player.whoAmI == Main.myPlayer) UpdateAimableParryLogic();
                if (ModLoader.TryGetMod("WeaponOutLite", out Mod weaponOut))
                {
                    ModPlayer woPlayer = null;
                    foreach (var mp in Player.ModPlayers)
                    {
                        if (mp.Mod == weaponOut && mp.Name == "WeaponOutPlayerRenderer")
                        {
                            woPlayer = mp;
                            break;
                        }
                    }
                    if (woPlayer != null)
                    {
                        InitializeWeaponOutReflection(weaponOut);
                        _woCombatTimerField?.SetValue(woPlayer, 0);
                        _woExpectedArmField?.SetValue(woPlayer, null);
                    }
                }
                Player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, netArmRotation);
                Player.SetCompositeArmFront(false, Player.CompositeArmStretchAmount.None, 0f);
            }
            else
            {
                if (ModLoader.TryGetMod("WeaponOutLite", out Mod weaponOutLite))
                    weaponOutLite.Call("HidePlayerHeldItem", Player.whoAmI);
                if (ShouldUseAimableParry())
                {
                    if (Player.whoAmI == Main.myPlayer) UpdateAimableParryLogic();
                    Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, netArmRotation);
                }
                else
                {
                    Player.bodyFrame.Y = Player.bodyFrame.Height * 3;
                }
            }
            if (!HitstopSystem.IsActive) specialStanceRotation += 0.06f;
            UpdateStanceVFX();
            if (Player.whoAmI == Main.myPlayer)
            {
                if (parryWindowTimer > 0) UnifiedParryCheck();
                else if (isReflectStanceActive) ContinuousProjectileReflectCheck();
            }
            if (Debug.ShowParryHitbox) DrawDebugParryHitbox();
        }
        private void UpdateParrySwingAnimation()
        {
            if (parryAnimationTimer > 0)
            {
                if (!HitstopSystem.IsActive) parryAnimationTimer--;
                float progress = parryAnimationTimer / (float)ParryAnimationDuration;
                float swing = (float)System.Math.Sin((1f - progress) * MathHelper.Pi);
                parryAnimationRotation = -MathHelper.ToRadians(45f) * swing * Player.direction;
            }
            else parryAnimationRotation = 0f;
        }
        private void ApplyDelayedPlayerKnockback()
        {
            if (delayedPlayerKnockbackVelocity == Vector2.Zero) return;
            Player.velocity = delayedPlayerKnockbackVelocity;
            delayedPlayerKnockbackVelocity = Vector2.Zero;
        }
    }
}