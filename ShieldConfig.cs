using System.ComponentModel;
using Terraria.ModLoader.Config;
using Microsoft.Xna.Framework;
namespace ParryBlockEtc.Configs
{
    public class ShieldConfig
    {
        [Header("$Mods.ParryBlockEtc.Configs.ShieldConfig.Headers.ShieldGeneralSettings")]
        [DefaultValue(true)]
        [BackgroundColor(255, 150, 50)]
        public bool UseWeaponConfigs { get; set; } = true;
        [DefaultValue(false)]
        [BackgroundColor(255, 100, 100)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ShieldConfig.DisableGlobalKnockbackImmunity.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ShieldConfig.DisableGlobalKnockbackImmunity.Tooltip")]
        public bool DisableGlobalKnockbackImmunity { get; set; } = false;
        [DefaultValue(false)]
        public bool AllowShieldParry { get; set; } = false;
        [DefaultValue(false)]
        public bool AllowParryWithoutWeapon { get; set; } = false;
        [DefaultValue(false)]
        public bool EnableShieldParryOnly { get; set; } = false;
        [Header("$Mods.ParryBlockEtc.Configs.ShieldConfig.Headers.ShieldVisuals")]
        [DefaultValue(false)]
        public bool DrawShieldMagicCircle { get; set; } = false;
        [DefaultValue(5)]
        [Range(1, 100)]
        public int ShieldMagicCircleRadius { get; set; } = 5;
        [Header("$Mods.ParryBlockEtc.Configs.ShieldConfig.Headers.ShieldLocalTimings")]
        [DefaultValue(20)]
        [Range(1, 1000)]
        public int ShieldParryWindow { get; set; } = 20;
        [DefaultValue(40)]
        [Range(0, 1000)]
        public int ShieldParryCooldown { get; set; } = 40;
        [DefaultValue(20)]
        [Range(0, 1000)]
        public int ShieldImmunityFrames { get; set; } = 20;
        [Header("$Mods.ParryBlockEtc.Configs.ShieldConfig.Headers.ShieldLocalStats")]
        [DefaultValue(25)]
        [Range(0, 100)]
        public int ShieldBlockDamageReduction { get; set; } = 25;
        [DefaultValue(75)]
        [Range(0, 1000)]
        public int ShieldParryDamageMultiplier { get; set; } = 75;
        [DefaultValue(15)]
        [Range(0, 1000)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ShieldConfig.ShieldManaCost.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.ShieldConfig.ShieldManaCost.Tooltip")]
        public int ShieldManaCost { get; set; } = 15;
        [Header("$Mods.ParryBlockEtc.Configs.ShieldConfig.Headers.ShieldProjectileSettings")]
        [DefaultValue(ReflectionBehavior.AimAtMouse)]
        public ReflectionBehavior ShieldReflectionMode { get; set; } = ReflectionBehavior.AimAtMouse;
        [DefaultValue(75)]
        [Range(0, 1000)]
        public int ShieldProjectileDamageMultiplier { get; set; } = 75;
        [Header("$Mods.ParryBlockEtc.Configs.ShieldConfig.Headers.ShieldLocalKnockback")]
        [DefaultValue(true)]
        public bool EnableShieldKnockbackOnEnemy { get; set; } = true;
        [DefaultValue(10)]
        [Range(0, 1000)]
        public int ShieldEnemyKnockbackStrength { get; set; } = 10;
        [DefaultValue(true)]
        public bool EnableShieldKnockbackOnPlayer { get; set; } = true;
        [DefaultValue(10)]
        [Range(0, 1000)]
        public int ShieldPlayerKnockbackStrength { get; set; } = 10;
        [Header("$Mods.ParryBlockEtc.Configs.ShieldConfig.Headers.ShieldLocalRewards")]
        [DefaultValue(10)]
        [Range(-1000, 1000)]
        public int ShieldManaOnParry { get; set; } = 10;
        [DefaultValue(5)]
        [Range(-1000, 1000)]
        public int ShieldHealOnParry { get; set; } = 5;
        [DefaultValue(0)]
        [Range(-100, 100)]
        public int ShieldHealPercentOnParry { get; set; } = 0;
        [Header("$Mods.ParryBlockEtc.Configs.ShieldConfig.Headers.ShieldToolRestrictions")]
        [DefaultValue(false)]
        public bool AllowShieldWithPickaxe { get; set; } = false;
        [DefaultValue(false)]
        public bool AllowShieldWithAxe { get; set; } = false;
        [DefaultValue(false)]
        public bool AllowShieldWithHammer { get; set; } = false;
        [Header("$Mods.ParryBlockEtc.Configs.ShieldConfig.Headers.ShieldSummonerRestrictions")]
        [DefaultValue(false)]
        public bool AllowShieldWithSummonStaff { get; set; } = false;
        [DefaultValue(false)]
        public bool AllowShieldWithWhip { get; set; } = false;
        [Header("$Mods.ParryBlockEtc.Configs.ShieldConfig.Headers.HandAndShieldOffsets")]
        [DefaultValue(28)]
        [Range(1, 300)]
        public int ShieldHitboxLength { get; set; } = 28;
        [DefaultValue(6)]
        [Range(-150, 150)]
        public int ShieldHitboxOffsetX { get; set; } = 6;
        [DefaultValue(4)]
        [Range(-150, 150)]
        public int ShieldHitboxOffsetY { get; set; } = 4;
        [DefaultValue(0)]
        [Range(-1000, 1000)]
        public int HandOffsetX { get; set; } = 0;
        [DefaultValue(0)]
        [Range(-1000, 1000)]
        public int HandOffsetY { get; set; } = 0;
        [DefaultValue(0)]
        [Range(-1000, 1000)]
        public int ShieldOffsetX { get; set; } = 0;
        [DefaultValue(-4)]
        [Range(-1000, 1000)]
        public int ShieldOffsetY { get; set; } = -4;
        [Header("$Mods.ParryBlockEtc.Configs.ShieldConfig.Headers.ShieldAudio")]
        [DefaultValue("Item_1")]
        [LabelKey("$Mods.ParryBlockEtc.Configs.ShieldConfig.ShieldParrySound.Label")]
        public string ShieldParrySound { get; set; } = "Item_1";
        public ShieldConfig Clone() => (ShieldConfig)MemberwiseClone();
    }
}