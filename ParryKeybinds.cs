using Terraria.ModLoader;
namespace ParryBlockEtc
{
    public class ParryKeybinds : ModSystem
    {
        public static ModKeybind Parry { get; private set; }
        public static ModKeybind ReflectStance { get; private set; }
        public static ModKeybind ShieldParry { get; private set; }
        public override void Load()
        {
            Parry = KeybindLoader.RegisterKeybind(Mod, "Parry", "Mouse2");
            ReflectStance = KeybindLoader.RegisterKeybind(Mod, "Reflect Stance", "V");
            ShieldParry = KeybindLoader.RegisterKeybind(Mod, "Shield Parry", "G");
        }
        public override void Unload()
        {
            Parry = null;
            ReflectStance = null;
            ShieldParry = null;
        }
    }
}