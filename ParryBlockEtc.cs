using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace ParryBlockEtc
{
    public enum MessageType : byte
    {
        PlayerParriedNPC,
        PlayerParriedProjectile,
        ServerSpawnParryEffects,
        SyncDefensiveStance,
        PlayerParriedDeathray
    }
    public class ParryBlockEtc : Mod
    {
        public static bool CalamityActive { get; private set; }
        public override void PostSetupContent()
        {
            CalamityActive = ModLoader.HasMod("CalamityMod");
        }
        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            MessageType msgType = (MessageType)reader.ReadByte();
            switch (msgType)
            {
                case MessageType.PlayerParriedNPC:
                    byte player_id_npc = reader.ReadByte();
                    short npc_id = reader.ReadInt16();
                    Vector2 parryPoint_npc = reader.ReadVector2();
                    int damage_multiplier_npc = reader.ReadInt32();
                    Vector2 client_aim_dir_npc = reader.ReadVector2();
                    if (Main.netMode == NetmodeID.Server)
                    {
                        if (Main.player.IndexInRange(player_id_npc))
                        {
                            ParryPlayer parryPlayer_npc = Main.player[player_id_npc].GetModPlayer<ParryPlayer>();
                            parryPlayer_npc.Server_HandleParry_NPC(npc_id, parryPoint_npc, damage_multiplier_npc, client_aim_dir_npc);
                        }
                    }
                    break;
                case MessageType.PlayerParriedProjectile:
                    byte player_id_proj = reader.ReadByte();
                    short originalProjWhoAmI = reader.ReadInt16();
                    int originalProjType = reader.ReadInt32();
                    Vector2 parryPoint_proj = reader.ReadVector2();
                    int originalDamage = reader.ReadInt32();
                    float originalKnockback = reader.ReadSingle();
                    int originalPenetrate = reader.ReadInt32();
                    Vector2 originalVelocity = reader.ReadVector2();
                    short owner_index = reader.ReadInt16();
                    int damage_multiplier_proj = reader.ReadInt32();
                    Vector2 client_aim_dir_proj = reader.ReadVector2();
                    if (Main.netMode == NetmodeID.Server)
                    {
                        if (Main.player.IndexInRange(player_id_proj))
                        {
                            ParryPlayer parryPlayer_proj = Main.player[player_id_proj].GetModPlayer<ParryPlayer>();
                            parryPlayer_proj.Server_HandleParry_Projectile(originalProjWhoAmI, originalProjType, parryPoint_proj, (float)originalDamage, originalKnockback, originalPenetrate, originalVelocity, owner_index, damage_multiplier_proj, true, client_aim_dir_proj);
                        }
                    }
                    break;
                case MessageType.ServerSpawnParryEffects:
                    byte parryingPlayerID = reader.ReadByte();
                    Vector2 parryPointEffects = reader.ReadVector2();
                    if (Main.netMode == NetmodeID.MultiplayerClient)
                    {
                        if (Main.player.IndexInRange(parryingPlayerID))
                        {
                            var parryPlayer = Main.player[parryingPlayerID].GetModPlayer<ParryPlayer>();
                            parryPlayer.PlaySuccessfulParrySound(parryPointEffects);
                            parryPlayer.SpawnSuccessfulParryVFX(parryPointEffects);
                            parryPlayer.TriggerRecoilAnimation();
                        }
                    }
                    break;
                case MessageType.SyncDefensiveStance:
                    byte player_id_sync = reader.ReadByte();
                    bool new_stance_state = reader.ReadBoolean();
                    byte new_special_stance_type = reader.ReadByte();
                    float new_arm_rotation = reader.ReadSingle();
                    sbyte new_direction = reader.ReadSByte();
                    int new_stacks = reader.ReadInt32();
                    bool new_reflect_state = reader.ReadBoolean();
                    bool new_shield_visual = reader.ReadBoolean();
                    if (Main.netMode == NetmodeID.Server)
                    {
                        if (Main.player.IndexInRange(player_id_sync))
                        {
                            var player = Main.player[player_id_sync];
                            var parryPlayer = player.GetModPlayer<ParryPlayer>();
                            parryPlayer.isInDefensiveStance = new_stance_state;
                            parryPlayer.specialStanceType = new_special_stance_type;
                            parryPlayer.netArmRotation = new_arm_rotation;
                            parryPlayer.summonRiposteStacks = new_stacks;
                            parryPlayer.isReflectStanceActive = new_reflect_state;
                            parryPlayer.useShieldVisual = new_shield_visual;
                            player.direction = new_direction;
                            var packet = GetPacket();
                            packet.Write((byte)MessageType.SyncDefensiveStance);
                            packet.Write(player_id_sync);
                            packet.Write(new_stance_state);
                            packet.Write(new_special_stance_type);
                            packet.Write(new_arm_rotation);
                            packet.Write(new_direction);
                            packet.Write(new_stacks);
                            packet.Write(new_reflect_state);
                            packet.Write(new_shield_visual);
                            packet.Send(-1, whoAmI);
                        }
                    }
                    else if (Main.netMode == NetmodeID.MultiplayerClient)
                    {
                        if (Main.player.IndexInRange(player_id_sync))
                        {
                            var player = Main.player[player_id_sync];
                            var parryPlayer = player.GetModPlayer<ParryPlayer>();
                            parryPlayer.isInDefensiveStance = new_stance_state;
                            parryPlayer.specialStanceType = new_special_stance_type;
                            parryPlayer.netArmRotation = new_arm_rotation;
                            parryPlayer.summonRiposteStacks = new_stacks;
                            parryPlayer.isReflectStanceActive = new_reflect_state;
                            parryPlayer.useShieldVisual = new_shield_visual;
                            player.direction = new_direction;
                        }
                    }
                    break;
                case MessageType.PlayerParriedDeathray:
                    byte player_id_ray = reader.ReadByte();
                    int proj_damage_ray = reader.ReadInt32();
                    Vector2 parry_point_ray = reader.ReadVector2();
                    int damage_multiplier_ray = reader.ReadInt32();
                    Vector2 velocity_ray = reader.ReadVector2();
                    if (Main.netMode == NetmodeID.Server)
                    {
                        if (Main.player.IndexInRange(player_id_ray))
                        {
                            ParryPlayer parryPlayer_ray = Main.player[player_id_ray].GetModPlayer<ParryPlayer>();
                            parryPlayer_ray.Server_HandleParry_Deathray(proj_damage_ray, parry_point_ray, damage_multiplier_ray, velocity_ray);
                        }
                    }
                    break;
            }
        }
    }
}