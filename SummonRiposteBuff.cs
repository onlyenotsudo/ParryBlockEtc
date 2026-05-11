using Terraria;
using Terraria.ModLoader;
namespace ParryBlockEtc
{
    public class SummonRiposteBuff : ModBuff
    {
        public override string Texture => "ParryBlockEtc/SummonRiposteBuff";
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
        }
        public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
        {
             var parryPlayer = Main.LocalPlayer.GetModPlayer<ParryPlayer>();
             if (parryPlayer.summonRiposteStacks > 0)
             {
                 tip += $"\nStacks: {parryPlayer.summonRiposteStacks}";
             }
        }
    }
}