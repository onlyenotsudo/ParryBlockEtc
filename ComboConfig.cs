using System.ComponentModel;
using Terraria.ModLoader.Config;
using Microsoft.Xna.Framework;
namespace ParryBlockEtc.Configs
{
    public enum ComboDisplayMode
    {
        AboveHead,
        ScreenTop,
        Custom
    }
    public class ComboConfig
    {
        [Header("$Mods.ParryBlockEtc.Configs.ComboConfig.Header")]
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.EnableComboSystem.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ComboConfig.EnableComboSystem.Tooltip")]
        public bool EnableComboSystem { get; set; } = true;
        [DefaultValue(10)]
        [Range(1, 100)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.MaxCombo.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ComboConfig.MaxCombo.Tooltip")]
        public int MaxCombo { get; set; } = 10;
        [DefaultValue(300)]
        [Range(60, 3600)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.ComboTimerDuration.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ComboConfig.ComboTimerDuration.Tooltip")]
        public int ComboTimerDuration { get; set; } = 300;
        [DefaultValue(5)]
        [Range(0, 100)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.DamageScalingPerCombo.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ComboConfig.DamageScalingPerCombo.Tooltip")]
        public int DamageScalingPerCombo { get; set; } = 5;
        [DefaultValue(5)]
        [Range(0, 100)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.RewardScalingPerCombo.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ComboConfig.RewardScalingPerCombo.Tooltip")]
        public int RewardScalingPerCombo { get; set; } = 5;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.LossOnWhiff.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ComboConfig.LossOnWhiff.Tooltip")]
        public bool LossOnWhiff { get; set; } = false;
        [DefaultValue(false)]
        public bool LoseAllOnDecay { get; set; } = false;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.PreventComboLossOnDamage.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ComboConfig.PreventComboLossOnDamage.Tooltip")]
        public bool PreventComboLossOnDamage { get; set; } = false;
        [Header("$Mods.ParryBlockEtc.Configs.ComboConfig.Headers.UI")]
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.ShowComboUI.Label")]
        public bool ShowComboUI { get; set; } = true;
        [DefaultValue(1)]
        [Range(1, 100)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.MinComboForText.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ComboConfig.MinComboForText.Tooltip")]
        public int MinComboForText { get; set; } = 1;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.ShowComboCombatText.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ComboConfig.ShowComboCombatText.Tooltip")]
        public bool ShowComboCombatText { get; set; } = false;
        [DefaultValue(typeof(Color), "255, 40, 100, 255")]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.ComboTextColor.Label")]
        public Color ComboTextColor { get; set; } = new Color(255, 40, 100, 255);
        [DefaultValue(typeof(Color), "255, 215, 0, 255")]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.MaxComboTextColor.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ComboConfig.MaxComboTextColor.Tooltip")]
        public Color MaxComboTextColor { get; set; } = new Color(255, 215, 0, 255);
        [DefaultValue(ComboDisplayMode.AboveHead)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.ComboDisplayMode.Label")]
        public ComboDisplayMode DisplayMode { get; set; } = ComboDisplayMode.AboveHead;
        [DefaultValue(0)]
        [Range(-1000, 1000)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.VerticalOffset.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ComboConfig.VerticalOffset.Tooltip")]
        public int VerticalOffset { get; set; } = 0;
        [DefaultValue(0)]
        [Range(-1000, 1000)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ComboConfig.HorizontalOffset.Label")]
        public int HorizontalOffset { get; set; } = 0;
        public ComboConfig Clone() => (ComboConfig)MemberwiseClone();
    }
}