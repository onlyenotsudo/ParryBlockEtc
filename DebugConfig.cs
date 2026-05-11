using System;
using System.ComponentModel;
namespace ParryBlockEtc.Configs
{
	public class DebugConfig
	{
		[DefaultValue(false)]
		public bool ShowParryHitbox;
		[DefaultValue(false)]
		public bool LogParryAttemptedWeapon;
        public DebugConfig Clone() => (DebugConfig)MemberwiseClone();
    }
}