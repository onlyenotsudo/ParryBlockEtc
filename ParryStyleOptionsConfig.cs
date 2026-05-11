using Newtonsoft.Json;
using System.ComponentModel;
using Terraria.ModLoader.Config;
namespace ParryBlockEtc.Configs
{
	public class ParryStyleOptionsConfig
	{
		[JsonIgnore]
		public ParryStyleChoice StyleStorage = ParryStyleChoice.BroadsideBlock;
		[LabelKey("$Mods.ParryBlockEtc.Configs.ParryStyleOptionsConfig.UseStatic.Label")]
		[TooltipKey("$Mods.ParryBlockEtc.Configs.ParryStyleOptionsConfig.UseStatic.Tooltip")]
		[DefaultValue(false)]
		public bool UseStatic
		{
			get => StyleStorage == ParryStyleChoice.Static;
			set
			{
				if (value) StyleStorage = ParryStyleChoice.Static;
			}
		}
		[LabelKey("$Mods.ParryBlockEtc.Configs.ParryStyleOptionsConfig.UseStandardAim.Label")]
		[TooltipKey("$Mods.ParryBlockEtc.Configs.ParryStyleOptionsConfig.UseStandardAim.Tooltip")]
		[DefaultValue(false)]
		public bool UseStandardAim
		{
			get => StyleStorage == ParryStyleChoice.StandardAim;
			set
			{
				if (value) StyleStorage = ParryStyleChoice.StandardAim;
			}
		}
		[LabelKey("$Mods.ParryBlockEtc.Configs.ParryStyleOptionsConfig.UseThrustAim.Label")]
		[TooltipKey("$Mods.ParryBlockEtc.Configs.ParryStyleOptionsConfig.UseThrustAim.Tooltip")]
		[DefaultValue(false)]
		public bool UseThrustAim
		{
			get => StyleStorage == ParryStyleChoice.ThrustAim;
			set
			{
				if (value) StyleStorage = ParryStyleChoice.ThrustAim;
			}
		}
		[LabelKey("$Mods.ParryBlockEtc.Configs.ParryStyleOptionsConfig.UseBroadsideBlock.Label")]
		[TooltipKey("$Mods.ParryBlockEtc.Configs.ParryStyleOptionsConfig.UseBroadsideBlock.Tooltip")]
		[DefaultValue(true)] 
		public bool UseBroadsideBlock
		{
			get => StyleStorage == ParryStyleChoice.BroadsideBlock;
			set
			{
				if (value) StyleStorage = ParryStyleChoice.BroadsideBlock;
			}
		}
		public override bool Equals(object obj)
		{
			return obj is ParryStyleOptionsConfig other && StyleStorage == other.StyleStorage;
		}
		public override int GetHashCode() => StyleStorage.GetHashCode();
	}
}