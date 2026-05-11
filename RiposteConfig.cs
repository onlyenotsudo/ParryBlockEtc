using System.ComponentModel;
using Terraria.ModLoader.Config;
namespace ParryBlockEtc.Configs
{
    public class RiposteConfig
    {
        [Header("$Mods.ParryBlockEtc.Configs.RiposteConfig.Header")]
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.EnableRiposte.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.EnableRiposte.Tooltip")]
        public bool EnableRiposte { get; set; } = true;
        [DefaultValue(150)]
        [Range(100, 1000000)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.RiposteDamageMultiplier.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.RiposteDamageMultiplier.Tooltip")]
        public int RiposteDamageMultiplier { get; set; } = 150;
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.PreventMinionsFromUsingRiposte.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.PreventMinionsFromUsingRiposte.Tooltip")]
        public bool PreventMinionsFromUsingRiposte { get; set; } = true;
        [Header("$Mods.ParryBlockEtc.Configs.RiposteConfig.Headers.SummonerBuff")]
        [DefaultValue(true)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.EnableSummonerBuff.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.EnableSummonerBuff.Tooltip")]
        public bool EnableSummonerBuff { get; set; } = true;
        [DefaultValue(600)] 
        [Range(60, 3600)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.SummonerBuffDuration.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.SummonerBuffDuration.Tooltip")]
        public int SummonerBuffDuration { get; set; } = 600;
        [DefaultValue(5)]
        [Range(1, 50)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.MaxBuffStacks.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.MaxBuffStacks.Tooltip")]
        public int MaxBuffStacks { get; set; } = 5;
        [DefaultValue(4)] 
        [Range(0, 100)]
        [LabelKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.MinionDamageBonusPerStack.Label")]
        [TooltipKey("$Mods.ParryBlockEtc.Configs.RiposteConfig.MinionDamageBonusPerStack.Tooltip")]
        public int MinionDamageBonusPerStack { get; set; } = 4;
        public RiposteConfig Clone() => (RiposteConfig)MemberwiseClone();
    }
}