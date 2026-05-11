using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System;
namespace ParryBlockEtc.Buffs
{
    public class BrokenStanceDebuff : ModBuff
    {
        public override string Texture => "ParryBlockEtc/BrokenStanceDebuff";
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.pvpBuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.moveSpeed *= 0.5f;
            player.maxRunSpeed *= 0.5f;
            player.accRunSpeed *= 0.5f;
            if (Math.Abs(player.velocity.X) > player.maxRunSpeed)
            {
                player.velocity.X = player.maxRunSpeed * Math.Sign(player.velocity.X);
            }
            if (Main.rand.NextBool(5))
            {
                int dustId = Dust.NewDust(player.position, player.width, player.height, DustID.Smoke, 0f, 0f, 100, Color.Gray, 1.0f);
                Main.dust[dustId].noGravity = true;
                Main.dust[dustId].velocity *= 0.5f;
            }
        }
    }
}