using System.ComponentModel;
using Terraria.ModLoader.Config;
namespace ParryBlockEtc.Configs
{
    public class KnockbackConfig
    {
        [Header("$Mods.ParryBlockEtc.Configs.KnockbackConfig.Headers.Knockback")]
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.EnableKnockbackOnEnemy.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.EnableKnockbackOnEnemy.Tooltip")]
        public bool EnableKnockbackOnEnemy { get; set; } = true;
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.EnableKnockbackOnPlayer.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.EnableKnockbackOnPlayer.Tooltip")]
        public bool EnableKnockbackOnPlayer { get; set; } = true;
        [DefaultValue(KnockbackBehavior.Directional)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.PlayerKnockbackMode.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.PlayerKnockbackMode.Tooltip")]
        public KnockbackBehavior PlayerKnockbackMode { get; set; } = KnockbackBehavior.Directional;
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.ScaleKnockbackWithDamage.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.ScaleKnockbackWithDamage.Tooltip")]
        public bool ScaleKnockbackWithDamage { get; set; } = true;
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.UseConsistentPogoScaling.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.UseConsistentPogoScaling.Tooltip")]
        public bool UseConsistentPogoScaling { get; set; } = true;
        [DefaultValue(50)]
        [Range(1, 100)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.FixedKnockbackValue.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.FixedKnockbackValue.Tooltip")]
        public int FixedKnockbackValue { get; set; } = 50;
        [Header("$Mods.ParryBlockEtc.Configs.KnockbackConfig.Headers.ClassRestrictions")]
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.DisableKnockbackForRanged.Label")]
        public bool DisableKnockbackForRanged { get; set; } = false;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.DisableKnockbackForMagic.Label")]
        public bool DisableKnockbackForMagic { get; set; } = false;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.KnockbackConfig.DisableKnockbackForSummon.Label")]
        public bool DisableKnockbackForSummon { get; set; } = false;
        public KnockbackConfig Clone() => (KnockbackConfig)MemberwiseClone();
    }
}