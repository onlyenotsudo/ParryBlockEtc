using System;
using System.ComponentModel;
using Terraria.ModLoader.Config;
namespace ParryBlockEtc.Configs
{
	public class TimingsConfig
	{
		[DefaultValue(25)]
		[Range(4, 10000)]
		public int ParryWindow = 25;
		[DefaultValue(45)]
		[Range(0, 10000)]
		public int ParryCooldown = 45;
		[DefaultValue(25)]
		[Range(0, 120)]
		public int ImmunityFramesOnSuccess = 25;
        public TimingsConfig Clone() => (TimingsConfig)MemberwiseClone();
    }
}