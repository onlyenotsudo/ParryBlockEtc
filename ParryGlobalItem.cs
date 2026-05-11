using Terraria;
using Terraria.ModLoader;
namespace ParryBlockEtc
{
    public class ParryGlobalItem : GlobalItem
    {
        public override bool? CanHitNPC(Item item, Player player, NPC target)
        {
            var parryPlayer = player.GetModPlayer<ParryPlayer>();
            if (!parryPlayer.isExecutingParryDamage)
            {
                if (parryPlayer.parrySafetyTimer > 0)
                {
                    return false;
                }
            }
            return null;
        }
    }
}