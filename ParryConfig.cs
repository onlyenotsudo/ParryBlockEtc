using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using ParryBlockEtc.Configs;
namespace ParryBlockEtc
{
    public class ParryConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;
        [Header("$Mods.ParryBlockEtc.Configs.ParryConfig.JuiceDescription")]
        [SeparatePage]
        public JuiceConfig Juice { get; set; } = new JuiceConfig();
        [Header("$Mods.ParryBlockEtc.Configs.ParryConfig.TimingsDescription")]
        [SeparatePage]
        public TimingsConfig Timings { get; set; } = new TimingsConfig();
        [Header("$Mods.ParryBlockEtc.Configs.ParryConfig.WeaponRulesDescription")]
        [SeparatePage]
        public WeaponRulesConfig WeaponRules { get; set; } = new WeaponRulesConfig();
        [Header("$Mods.ParryBlockEtc.Configs.ParryConfig.CoreMechanicsDescription")]
        [SeparatePage]
        public CoreMechanicsConfig CoreMechanics { get; set; } = new CoreMechanicsConfig();
        [Header("$Mods.ParryBlockEtc.Configs.ParryConfig.ComboDescription")]
        [SeparatePage]
        public ComboConfig Combo { get; set; } = new ComboConfig();
        [Header("$Mods.ParryBlockEtc.Configs.ParryConfig.ShieldDescription")]
        [SeparatePage]
        public ShieldConfig Shield { get; set; } = new ShieldConfig();
        [Header("$Mods.ParryBlockEtc.Configs.ParryConfig.RiposteDescription")]
        [SeparatePage]
        public RiposteConfig Riposte { get; set; } = new RiposteConfig();
        [Header("$Mods.ParryBlockEtc.Configs.ParryConfig.KnockbackDescription")]
        [SeparatePage]
        public KnockbackConfig Knockback { get; set; } = new KnockbackConfig();
        [Header("$Mods.ParryBlockEtc.Configs.ParryConfig.DebugDescription")]
        [SeparatePage]
        public DebugConfig Debug { get; set; } = new DebugConfig();
        public override ModConfig Clone()
        {
            var clone = (ParryConfig)base.Clone();
            clone.Juice = Juice.Clone();
            clone.Timings = Timings.Clone();
            clone.WeaponRules = WeaponRules.Clone();
            clone.CoreMechanics = CoreMechanics.Clone();
            clone.Combo = Combo.Clone();
            clone.Riposte = Riposte.Clone();
            clone.Knockback = Knockback.Clone();
            clone.Debug = Debug.Clone();
            clone.Shield = Shield.Clone();
            return clone;
        }
    }
}