using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace ParryBlockEtc
{
    public class ParryCooldownDebuff : ModBuff
    {
        public override string Texture => "ParryBlockEtc/ParryCooldownDebuff";
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.pvpBuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
    }
}