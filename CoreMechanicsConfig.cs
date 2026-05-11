using Newtonsoft.Json;
using System.ComponentModel;
using Terraria.ModLoader.Config;
namespace ParryBlockEtc.Configs
{
    public enum ProjectileParryAction
    {
        Reflect,
        Absorb,
        Disable
    }
    public class CoreMechanicsConfig
    {
        [Header("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.Headers.ParryStyle")]
        [Expand(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ParryStyleOptions.Label")]
        public ParryStyleOptionsConfig ParryStyleOptions { get; set; } = new ParryStyleOptionsConfig();
        [JsonIgnore]
        public ParryStyleChoice ParryStyle => ParryStyleOptions.StyleStorage;
        [Header("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.Headers.CoreMechanics")]
        [DefaultValue(10)]
        [Range(0, 1000)]
        public int ManaCost { get; set; } = 10;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.AllowStanceWithoutMana.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.AllowStanceWithoutMana.Tooltip")]
        public bool AllowStanceWithoutMana { get; set; } = false;
        [DefaultValue(25)]
        [Range(0, 1000)]
        public int BlockDamageReduction { get; set; } = 25;
        [DefaultValue(75)]
        [Range(0, 1000)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ParryDamageMultiplier.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ParryDamageMultiplier.Tooltip")]
        public int ParryDamageMultiplier { get; set; } = 75; 
        [DefaultValue(75)]
        [Range(0, 1000)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ReflectDamageMultiplier.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ReflectDamageMultiplier.Tooltip")]
        public int ReflectDamageMultiplier { get; set; } = 75;
        [DefaultValue(ProjectileParryAction.Reflect)]
        public ProjectileParryAction ProjectileParryMode { get; set; } = ProjectileParryAction.Reflect;
        [DefaultValue(ReflectionBehavior.AimAtMouse)]
        public ReflectionBehavior ProjectileReflectionMode { get; set; } = ReflectionBehavior.AimAtMouse;
        [DefaultValue(true)]
        public bool ResetCooldownOnSuccess { get; set; } = true;
        [DefaultValue(true)]
        public bool ParryContactWithWeapon { get; set; } = true;
        [Header("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.Headers.ReflectStanceSettings")]
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.EnableReflectStanceManaCost.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.EnableReflectStanceManaCost.Tooltip")]
        public bool EnableReflectStanceManaCost { get; set; } = true;
        [DefaultValue(15)]
        [Range(0, 200)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ReflectStanceManaDrain.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ReflectStanceManaDrain.Tooltip")]
        public int ReflectStanceManaDrain { get; set; } = 15;
        [Header("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.Headers.InteractionSafety")]
        [DefaultValue(true)]
        [BackgroundColor(150, 180, 200)]
        public bool InteractionSafetyAutoDisable { get; set; } = true;
        [DefaultValue(false)]
        [BackgroundColor(150, 180, 200)]
        public bool InteractionSafetyForceDisable { get; set; } = false;
        [Header("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.Headers.ProgressionScaling")]
        [DefaultValue(0)]
        [Range(0, 1000)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ManualBossDefeatCount.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ManualBossDefeatCount.Tooltip")]
        public int ManualBossDefeatCount { get; set; } = 0;
        [DefaultValue(25)]
        [Range(0, 1000)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ProgressionDamageBonusPercent.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ProgressionDamageBonusPercent.Tooltip")]
        public int ProgressionDamageBonusPercent { get; set; } = 25;
        [Header("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.Headers.ManaScaling")]
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.EnableManaScaling.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.EnableManaScaling.Tooltip")]
        public bool EnableManaScaling { get; set; } = false;
        [DefaultValue(10)]
        [Range(-1000, 1000)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ScalingManaBase.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ScalingManaBase.Tooltip")]
        public int ScalingManaBase { get; set; } = 10;
        [DefaultValue(0)]
        [Range(-500, 500)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ScalingManaCoefficient.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ScalingManaCoefficient.Tooltip")]
        public int ScalingManaCoefficient { get; set; } = 0;
        [DefaultValue(100)]
        [Range(0, 2000)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.MaxScaledMana.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.MaxScaledMana.Tooltip")]
        public int MaxScaledMana { get; set; } = 100;
        [Header("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.Headers.RadiusSettings")]
        [DefaultValue(4)]
        [Range(1, 50)]
        [Slider]
        public int MagicParryRadius { get; set; } = 4;
        [DefaultValue(5)]
        [Range(1, 50)]
        [Slider]
        public int SummonParryRadius { get; set; } = 5;
        [DefaultValue(5)]
        [Range(1, 50)]
        [Slider]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.MeleeParryRadius.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.MeleeParryRadius.Tooltip")]
        public int MeleeParryRadius { get; set; } = 5;
        [Header("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.Headers.ParryRewards")]
        [DefaultValue(5)]
        [Range(-1000, 1000)]
        public int ManaOnParry { get; set; } = 5;
        [DefaultValue(0)]
        [Range(-1000, 1000)]
        public int HealOnParry { get; set; } = 0;
        [DefaultValue(0)]
        [Range(-100, 100)]
        public int HealOnParryPercent { get; set; } = 0;
        [Header("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.Headers.ReflectedHitRewards")]
        [DefaultValue(10)]
        [Range(-1000, 1000)]
        public int ManaOnReflectedHit { get; set; } = 10;
        [DefaultValue(0)]
        [Range(-1000, 1000)]
        public int HealOnReflectedHit { get; set; } = 0;
        [DefaultValue(2)]
        [Range(-100, 100)]
        public int HealOnReflectedHitPercent { get; set; } = 2;
        [Header("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.Headers.UnparryableAttacks")]
        [DefaultValue(false)]
        public bool EnableUnparryableAttacks { get; set; } = false;
        [DefaultValue(75)]
        public int UnparryableDamageThreshold { get; set; } = 75;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ApplyBrokenStanceOnFailure.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.ApplyBrokenStanceOnFailure.Tooltip")]
        public bool ApplyBrokenStanceOnFailure { get; set; } = false;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.PreventDamageOnBrokenStance.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.PreventDamageOnBrokenStance.Tooltip")]
        public bool PreventDamageOnBrokenStance { get; set; } = false;
        [DefaultValue(180)]
        [Range(60, 600)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.CoreMechanicsConfig.BrokenStanceDuration.Label")]
        public int BrokenStanceDuration { get; set; } = 180;
        public CoreMechanicsConfig Clone()
        {
            var clone = (CoreMechanicsConfig)MemberwiseClone();
            clone.ParryStyleOptions = new ParryStyleOptionsConfig
            {
                StyleStorage = this.ParryStyleOptions.StyleStorage
            };
            return clone;
        }
    }
}