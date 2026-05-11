using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json; 
using Terraria.ModLoader.Config;
namespace ParryBlockEtc.Configs
{
    public enum ParryStyleChoice { Static, StandardAim, ThrustAim, BroadsideBlock }
    public enum ReflectionBehavior { AutoTarget, TrueReflection, AimAtMouse }
    public enum KnockbackBehavior { Standard, Directional }
    public enum OverrideStyle { WeaponSprite = 0, MurasamaExclusive = 1, OrbitingSwords = 2, MagicShield = 3, SummonBirds = 4, ForceStandardAim = 5, ForceThrustAim = 6, ForceBroadside = 7, SimpleIcon = 8 }
    public class OverrideStyleSelection
    {
        [JsonIgnore]
        public OverrideStyle Style = OverrideStyle.WeaponSprite;
        [LabelKey("$Mods.ParryBlockEtc.Configs.Common.Styles.WeaponSprite")]
        [DefaultValue(true)]
        public bool WeaponSprite
        {
            get => Style == OverrideStyle.WeaponSprite;
            set { if (value) Style = OverrideStyle.WeaponSprite; }
        }
        [LabelKey("$Mods.ParryBlockEtc.Configs.Common.Styles.OrbitingSwords")]
        [DefaultValue(false)]
        public bool OrbitingSwords
        {
            get => Style == OverrideStyle.OrbitingSwords;
            set { if (value) Style = OverrideStyle.OrbitingSwords; }
        }
        [LabelKey("$Mods.ParryBlockEtc.Configs.Common.Styles.MagicShield")]
        [DefaultValue(false)]
        public bool MagicShield
        {
            get => Style == OverrideStyle.MagicShield;
            set { if (value) Style = OverrideStyle.MagicShield; }
        }
        [LabelKey("$Mods.ParryBlockEtc.Configs.Common.Styles.SummonBirds")]
        [DefaultValue(false)]
        public bool SummonBirds
        {
            get => Style == OverrideStyle.SummonBirds;
            set { if (value) Style = OverrideStyle.SummonBirds; }
        }
        [LabelKey("$Mods.ParryBlockEtc.Configs.Common.Styles.ForceStandardAim")]
        [DefaultValue(false)]
        public bool ForceStandardAim
        {
            get => Style == OverrideStyle.ForceStandardAim;
            set { if (value) Style = OverrideStyle.ForceStandardAim; }
        }
        [LabelKey("$Mods.ParryBlockEtc.Configs.Common.Styles.ForceThrustAim")]
        [DefaultValue(false)]
        public bool ForceThrustAim
        {
            get => Style == OverrideStyle.ForceThrustAim;
            set { if (value) Style = OverrideStyle.ForceThrustAim; }
        }
        [LabelKey("$Mods.ParryBlockEtc.Configs.Common.Styles.ForceBroadside")]
        [DefaultValue(false)]
        public bool ForceBroadside
        {
            get => Style == OverrideStyle.ForceBroadside;
            set { if (value) Style = OverrideStyle.ForceBroadside; }
        }
        [LabelKey("$Mods.ParryBlockEtc.Configs.Common.Styles.SimpleIcon")]
        [DefaultValue(false)]
        public bool SimpleIcon
        {
            get => Style == OverrideStyle.SimpleIcon;
            set { if (value) Style = OverrideStyle.SimpleIcon; }
        }
        public override bool Equals(object obj)
        {
            return obj is OverrideStyleSelection other && Style == other.Style;
        }
        public override int GetHashCode() => Style.GetHashCode();
    }
    public class StyleOverrideDefinition
    {
        [LabelKey("$Mods.ParryBlockEtc.Configs.Common.Item")]
        public ItemDefinition Item { get; set; }
        [LabelKey("$Mods.ParryBlockEtc.Configs.Common.Style")]
        public OverrideStyleSelection StyleSettings { get; set; } = new OverrideStyleSelection();
        [LabelKey("$Mods.ParryBlockEtc.Configs.Common.AngleOffset")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.Common.AngleOffsetTooltip")]
        [DefaultValue(0)]
        [Range(-360, 360)]
        public int AngleOffset { get; set; } = 0;
        [JsonIgnore]
        public OverrideStyle Style => StyleSettings.Style;
    }
    public class WeaponRulesConfig
    {
        [Header("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.Headers.GlobalStyle")]
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.EnableGlobalStyle.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.EnableGlobalStyle.Tooltip")]
        public bool EnableGlobalStyle { get; set; } = false;
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.GlobalStyle.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.GlobalStyle.Tooltip")]
        public OverrideStyleSelection GlobalStyle { get; set; } = new OverrideStyleSelection();
        [Header("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.Headers.MinimalistMode")]
        [DefaultValue(0.4f)]
        [Range(0f, 1f)]
        [Increment(0.1f)] 
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.MinimalistOpacityMin.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.MinimalistOpacityMin.Tooltip")]
        public float MinimalistOpacityMin { get; set; } = 0.4f;
        [DefaultValue(0.7f)]
        [Range(0f, 1f)]
        [Increment(0.1f)] 
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.MinimalistOpacityMax.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.MinimalistOpacityMax.Tooltip")]
        public float MinimalistOpacityMax { get; set; } = 0.7f;
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.MinimalistHover.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.MinimalistHover.Tooltip")]
        public bool MinimalistHover { get; set; } = true;
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.MinimalistPulse.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.MinimalistPulse.Tooltip")]
        public bool MinimalistPulse { get; set; } = true;
        [DefaultValue(-6)]
        [Range(-100, 100)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.MinimalistYOffset.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.MinimalistYOffset.Tooltip")]
        public int MinimalistYOffset { get; set; } = -6;
        [Header("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.Headers.VisualToggles")]
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.DisableSummonBirdsVisual.Label")]
        public bool DisableSummonBirdsVisual { get; set; } = false;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.DisableMagicShieldVisual.Label")]
        public bool DisableMagicShieldVisual { get; set; } = false;
        [Header("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.Headers.AllowedWeaponClasses")]
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.RestrictToMeleeOnly.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.RestrictToMeleeOnly.Tooltip")]
        public bool RestrictToMeleeOnly { get; set; } = false;
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.AllowMagicToParry.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.AllowMagicToParry.Tooltip")]
        public bool AllowMagicToParry { get; set; } = true;
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.AllowRangedToParry.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.AllowRangedToParry.Tooltip")]
        public bool AllowRangedToParry { get; set; } = true;
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.AllowWhipsToParry.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.AllowWhipsToParry.Tooltip")]
        public bool AllowWhipsToParry { get; set; } = true;
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.AllowSummonStaffsToParry.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.AllowSummonStaffsToParry.Tooltip")]
        public bool AllowSummonStaffsToParry { get; set; } = true;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.ForbidPickaxes.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.ForbidPickaxes.Tooltip")]
        public bool ForbidPickaxes { get; set; } = false;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.ForbidAxes.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.ForbidAxes.Tooltip")]
        public bool ForbidAxes { get; set; } = false;
        [DefaultValue(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.ForbidHammers.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.ForbidHammers.Tooltip")]
        public bool ForbidHammers { get; set; } = false;
        [Header("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.Headers.Lists")]
        [Expand(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.Blacklist.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.Blacklist.Tooltip")]
        public List<ItemDefinition> Blacklist { get; set; } = new List<ItemDefinition>();
        [Expand(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.Whitelist.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.Whitelist.Tooltip")]
        public List<ItemDefinition> Whitelist { get; set; } = new List<ItemDefinition>();
        [Expand(false)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.StyleOverrides.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.WeaponRulesConfig.StyleOverrides.Tooltip")]
        public List<StyleOverrideDefinition> StyleOverrides { get; set; } = new List<StyleOverrideDefinition>();
        public WeaponRulesConfig Clone()
        {
             var clone = (WeaponRulesConfig)MemberwiseClone();
             clone.GlobalStyle = new OverrideStyleSelection { Style = this.GlobalStyle.Style };
             clone.Blacklist = new List<ItemDefinition>(this.Blacklist);
             clone.Whitelist = new List<ItemDefinition>(this.Whitelist);
             clone.StyleOverrides = new List<StyleOverrideDefinition>(this.StyleOverrides);
             return clone;
        }
    }
}