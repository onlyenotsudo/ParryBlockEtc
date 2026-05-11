using Terraria.ModLoader;
using Terraria;
namespace ParryBlockEtc
{
    public partial class ParryPlayer : ModPlayer
    {
        public override void CopyClientState(ModPlayer targetCopy)
        {
            ParryPlayer clone = (ParryPlayer)targetCopy;
            clone.isInDefensiveStance = isInDefensiveStance;
            clone.specialStanceType = specialStanceType;
            clone.netArmRotation = netArmRotation;
            clone.summonRiposteStacks = summonRiposteStacks;
            clone.isReflectStanceActive = isReflectStanceActive;
            clone.useShieldVisual = useShieldVisual;
        }
        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            ParryPlayer clone = (ParryPlayer)clientPlayer;
            bool stanceStateChanged = clone.isInDefensiveStance != isInDefensiveStance || clone.specialStanceType != specialStanceType;
            bool stacksChanged = clone.summonRiposteStacks != summonRiposteStacks;
            bool reflectChanged = clone.isReflectStanceActive != isReflectStanceActive;
            bool shieldChanged = clone.useShieldVisual != useShieldVisual;
            bool rotationSignificantlyChanged = System.Math.Abs(lastSentNetArmRotation - netArmRotation) > 0.025f;
            bool directionChanged = clone.Player.direction != Player.direction;
            bool aimStateChanged = isInDefensiveStance && ShouldUseAimableParry() && (rotationSignificantlyChanged || directionChanged);
            if (stanceStateChanged || aimStateChanged || stacksChanged || reflectChanged || shieldChanged)
            {
                var packet = Mod.GetPacket();
                packet.Write((byte)MessageType.SyncDefensiveStance);
                packet.Write((byte)Player.whoAmI);
                packet.Write(isInDefensiveStance);
                packet.Write(specialStanceType);
                packet.Write(netArmRotation);
                packet.Write((sbyte)Player.direction);
                packet.Write(summonRiposteStacks);
                packet.Write(isReflectStanceActive);
                packet.Write(useShieldVisual);
                packet.Send();
                lastSentNetArmRotation = netArmRotation;
            }
        }
    }
}