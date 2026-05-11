using System;
using System.ComponentModel;
using Microsoft.Xna.Framework;
using Terraria.ModLoader.Config;
namespace ParryBlockEtc.Configs
{
	public class JuiceConfig
	{
		[Header("$Mods.ParryBlockEtc.Configs.JuiceConfig.Headers.Hitstop")]
		[DefaultValue(false)]
		public bool EnableHitstop;
		[DefaultValue(6)]
		[Range(1, 60)]
		public int HitstopDuration = 6;
		[Header("$Mods.ParryBlockEtc.Configs.JuiceConfig.Headers.ScalableHitstop")]
		[DefaultValue(false)]
		public bool ScaleHitstopWithDamage;
		[DefaultValue(30)]
		[Range(1, 120)]
		public int MaxScaledHitstopDuration = 30;
		[DefaultValue(2)]
		[Range(0, 20)]
		public int HitstopDamageScalingFactor = 2;
		[Header("$Mods.ParryBlockEtc.Configs.JuiceConfig.Headers.OtherEffects")]
		[DefaultValue(false)]
		public bool EnableScreenFlash;
		[DefaultValue(0.4f)]
		[Range(0.1f, 1f)]
		[Increment(0.1f)] 
		public float ScreenFlashIntensity = 0.4f;
		[DefaultValue(typeof(Color), "255, 255, 255, 255")]
		public Color ScreenFlashColor = new Color(255, 255, 255, 255);
		[DefaultValue(false)]
		public bool ShowManaConsumptionText { get; set; } = false;
		[DefaultValue(typeof(Color), "150, 150, 150, 255")]
		public Color ManaConsumptionTextColor { get; set; } = new Color(150, 150, 150, 255);
		[DefaultValue(false)]
		public bool EnableCameraShake;
		[DefaultValue(0.5f)]
		[Range(0.1f, 20f)] 
		[Increment(0.1f)] 
		public float CameraShakeIntensity = 0.5f;
		[DefaultValue(0)]
		[Range(-90, 90)]
		public int ParryAngleDegrees;
		[DefaultValue(0)]
		[Range(-50, 50)]
		public int OffsetX;
		[DefaultValue(10)]
		[Range(-50, 50)]
		public int OffsetY = 10;
		[Header("$Mods.ParryBlockEtc.Configs.JuiceConfig.Headers.Sounds")]
		[DefaultValue("Item_1")]
		public string EnterStanceSoundIdentifier = "Item_1";
		[DefaultValue("Item_37")]
		public string SuccessfulParrySoundIdentifier = "Item_37";
		[DefaultValue("Item_62")]
		[LabelKey("$Mods.ParryBlockEtc.Configs.JuiceConfig.RiposteSoundIdentifier.Label")]
		[TooltipKey("$Mods.ParryBlockEtc.Configs.JuiceConfig.RiposteSoundIdentifier.Tooltip")]
		public string RiposteSoundIdentifier = "Item_62";
		public JuiceConfig Clone() => (JuiceConfig)MemberwiseClone();
	}
}