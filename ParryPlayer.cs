using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ID;
using ParryBlockEtc.Configs;
using ParryBlockEtc.Buffs;
using System.Reflection;
using Terraria.DataStructures;
namespace ParryBlockEtc
{
    public partial class ParryPlayer : ModPlayer
    {
        public ParryConfig config;
        public JuiceConfig Juice => config.Juice;
        public TimingsConfig Timings => config.Timings;
        public WeaponRulesConfig WeaponRules => config.WeaponRules;
        public CoreMechanicsConfig CoreMechanics => config.CoreMechanics;
        public ComboConfig Combo => config.Combo;
        public RiposteConfig Riposte => config.Riposte;
        public KnockbackConfig Knockback => config.Knockback;
        public DebugConfig Debug => config.Debug;
        public int parryWindowTimer;
        public int parryCooldownTimer;
        public int parrySafetyTimer;
        public int parryImmunityTimer;
        public bool isInDefensiveStance;
        public bool useShieldVisual;
        public byte specialStanceType;
        public bool isReflectStanceActive;
        internal float reflectStanceManaAccumulator;
        internal int? overrideAngleOffset;
        public float netArmRotation;
        public float lastSentNetArmRotation; 
        public int screenFlashTimer;
        public float screenFlashIntensity;
        public Color screenFlashColor;
        public bool riposteIsCharged;
        public int summonRiposteStacks;
        public int comboCount;
        public int comboTimer;
        public bool successfulParryInCurrentWindow;
        public bool isExecutingParryDamage;
        public bool isRiposteStrike;
        internal bool _appliedRiposteEffectsThisTick;
        public bool isHittingWithProjectile;
        internal bool _justHitWithProjectile;
        public bool playedFailSoundThisTick;
        internal int _oldHeldItem;
        internal bool _wasInStanceLastFrame;
        internal float specialStanceRotation = 0f;
        internal readonly int[] orbitingEntityIDs = new int[10] { -1, -1, -1, -1, -1, -1, -1, -1, -1, -1 };
        private int parryAnimationTimer;
        internal const int ParryAnimationDuration = 20;
        public float parryAnimationRotation;
        internal int playerKnockbackDelayTimer = 0;
        internal Vector2 delayedPlayerKnockbackVelocity = Vector2.Zero;
        private static FieldInfo _woExpectedArmField;
        private static FieldInfo _woCombatTimerField;
        private bool _woReflectionInitialized = false;
        private PlayerDrawSet _tempDrawSet = new();
        private List<DrawData> _tempDrawData = new();
        private List<int> _tempDust = new();
        private List<int> _tempGore = new();
        public override void Initialize()
        {
            config = ModContent.GetInstance<ParryConfig>();
            riposteIsCharged = false;
        }
        public override void OnEnterWorld()
        {
            PreloadSpearTexture(Player.HeldItem);
            PreloadChanneledToolTexture(Player.HeldItem);
            comboCount = 0;
            comboTimer = 0;
        }
        public override void OnRespawn()
        {
            riposteIsCharged = false;
            summonRiposteStacks = 0;
            comboCount = 0;
            comboTimer = 0;
            isReflectStanceActive = false;
        }
        public override void ResetEffects()
        {
            _justHitWithProjectile = false;
            playedFailSoundThisTick = false;
            overrideAngleOffset = null;
            if (!Player.HasBuff(ModContent.BuffType<SummonRiposteBuff>()))
            {
                summonRiposteStacks = 0;
            }
        }
        public override void PostUpdateEquips()
        {
            if (ShieldConfig.DisableGlobalKnockbackImmunity)
            {
                Player.noKnockback = false;
            }
        }
        public override bool CanUseItem(Item item)
        {
            if (Player.HasBuff(ModContent.BuffType<BrokenStanceDebuff>()))
            {
                return base.CanUseItem(item);
            }
            return base.CanUseItem(item);
        }
        public override void PostUpdateMiscEffects()
        {
            if (summonRiposteStacks > 0)
            {
                float damageBonus = (Riposte.MinionDamageBonusPerStack * summonRiposteStacks) / 100f;
                Player.GetDamage(DamageClass.Summon) += damageBonus;
            }
            if (Combo.EnableComboSystem && comboCount > 0)
            {
                comboTimer--;
                if (comboTimer <= 0)
                {
                    if (Combo.LoseAllOnDecay)
                    {
                        comboCount = 0;
                    }
                    else
                    {
                        comboCount--;
                    }
                    if (comboCount > 0)
                    {
                        comboTimer = Combo.ComboTimerDuration;
                        if (Combo.ShowComboCombatText)
                        {
                            CombatText.NewText(Player.getRect(), Combo.ComboTextColor, Language.GetTextValue("Mods.ParryBlockEtc.CombatText.ComboDecay", comboCount));
                        }
                    }
                    else
                    {
                        comboCount = 0;
                        comboTimer = 0;
                        if (Combo.ShowComboCombatText)
                        {
                            CombatText.NewText(Player.getRect(), Combo.ComboTextColor, Language.GetTextValue("Mods.ParryBlockEtc.CombatText.ComboLost"));
                        }
                    }
                }
            }
        }
        public float GetTotalDamageMultiplier()
        {
            float progressionBonus = (CoreMechanics.ManualBossDefeatCount * (CoreMechanics.ProgressionDamageBonusPercent / 100f));
            float comboBonus = 0f;
            if (Combo.EnableComboSystem && comboCount > 0)
            {
                comboBonus = (comboCount * (Combo.DamageScalingPerCombo / 100f));
            }
            return 1f + progressionBonus + comboBonus;
        }
        public float GetComboRewardMultiplier()
        {
            if (!Combo.EnableComboSystem || comboCount <= 0) return 1f;
            return 1f + (comboCount * (Combo.RewardScalingPerCombo / 100f));
        }
        public void ResetCombo()
        {
            if (Combo.PreventComboLossOnDamage) return;
            if (comboCount > 0)
            {
                comboCount = 0;
                comboTimer = 0;
                if (Combo.ShowComboCombatText)
                {
                    CombatText.NewText(Player.getRect(), Combo.ComboTextColor, Language.GetTextValue("Mods.ParryBlockEtc.CombatText.ComboLost"));
                }
            }
        }
        private void InitializeWeaponOutReflection(Mod weaponOut)
        {
            if (_woReflectionInitialized) return;
            var rendererType = weaponOut.Code.GetType("WeaponOutLite.Common.Players.WeaponOutPlayerRenderer");
            if (rendererType != null)
            {
                _woExpectedArmField = rendererType.GetField("expectedFrontArmThisFrame", BindingFlags.NonPublic | BindingFlags.Instance);
                _woCombatTimerField = rendererType.GetField("CombatDelayTimer", BindingFlags.Public | BindingFlags.Instance);
            }
            _woReflectionInitialized = true;
        }
    }
}