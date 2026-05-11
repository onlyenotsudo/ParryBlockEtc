using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Reflection;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;
using ParryBlockEtc.Configs;
namespace ParryBlockEtc
{
    public class ParryComboUISystem : ModSystem
    {
        private bool _reflectionInitialized = false;
        private Mod _classUltMod;
        private FieldInfo _meleeChargeField;
        private FieldInfo _rangedChargeField;
        private FieldInfo _magicChargeField;
        private FieldInfo _summonerChargeField;
        private FieldInfo _clickerChargeField;
        private MethodInfo _getCurrentChargeMethod;
        private MethodInfo _getConfigInstanceMethod;
        private PropertyInfo _generalConfigProp;
        private FieldInfo _enableMultiClassField;
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int resourceBarIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Resource Bars"));
            if (resourceBarIndex != -1)
            {
                layers.Insert(resourceBarIndex, new LegacyGameInterfaceLayer(
                    "ParryBlockEtc: Combo Counter",
                    DrawComboCounterUI,
                    InterfaceScaleType.UI)
                );
            }
        }
        private void InitializeReflection()
        {
            if (_reflectionInitialized) return;
            _reflectionInitialized = true;
            if (ModLoader.TryGetMod("ClassUlt", out _classUltMod))
            {
                var playerType = _classUltMod.Code.GetType("ClassUlt.ClassUltPlayer");
                var configType = _classUltMod.Code.GetType("ClassUlt.Configs.ClassUltConfig");
                var generalConfigType = _classUltMod.Code.GetType("ClassUlt.Configs.GeneralConfig");
                if (playerType != null)
                {
                    _meleeChargeField = playerType.GetField("meleeCharge", BindingFlags.Public | BindingFlags.Instance);
                    _rangedChargeField = playerType.GetField("rangedCharge", BindingFlags.Public | BindingFlags.Instance);
                    _magicChargeField = playerType.GetField("magicCharge", BindingFlags.Public | BindingFlags.Instance);
                    _summonerChargeField = playerType.GetField("summonerCharge", BindingFlags.Public | BindingFlags.Instance);
                    _clickerChargeField = playerType.GetField("clickerCharge", BindingFlags.Public | BindingFlags.Instance);
                    _getCurrentChargeMethod = playerType.GetMethod("GetCurrentCharge", BindingFlags.Public | BindingFlags.Instance);
                }
                if (configType != null && generalConfigType != null)
                {
                    var modContentMethod = typeof(ModContent).GetMethod("GetInstance", BindingFlags.Public | BindingFlags.Static);
                    if (modContentMethod != null)
                    {
                        _getConfigInstanceMethod = modContentMethod.MakeGenericMethod(configType);
                    }
                    _generalConfigProp = configType.GetProperty("General", BindingFlags.Public | BindingFlags.Instance);
                    _enableMultiClassField = generalConfigType.GetField("EnableMultiClassCharges", BindingFlags.Public | BindingFlags.Instance);
                }
            }
        }
        private ModPlayer _cachedClassUltPlayer;
        private int GetClassUltLineCount(Player player)
        {
            if (_classUltMod == null || _getConfigInstanceMethod == null) return 0;
            try
            {
                
                
                if (_classUltMod.TryFind<ModPlayer>("ClassUltPlayer", out var baseModPlayer) &&
                    player.TryGetModPlayer(baseModPlayer, out ModPlayer classUltPlayer))
                {
                    object configInstance = _getConfigInstanceMethod.Invoke(null, null);
                    object generalConfigObj = _generalConfigProp.GetValue(configInstance);
                    bool enableMultiClass = (bool)_enableMultiClassField.GetValue(generalConfigObj);
                    if (!enableMultiClass)
                    {
                        int currentCharge = (int)_getCurrentChargeMethod.Invoke(classUltPlayer, null);
                        return currentCharge > 0 ? 1 : 0;
                    }
                    else
                    {
                        int lines = 0;
                        if ((int)_meleeChargeField.GetValue(classUltPlayer) > 0) lines++;
                        if ((int)_rangedChargeField.GetValue(classUltPlayer) > 0) lines++;
                        if ((int)_magicChargeField.GetValue(classUltPlayer) > 0) lines++;
                        if ((int)_summonerChargeField.GetValue(classUltPlayer) > 0) lines++;
                        if ((int)_clickerChargeField.GetValue(classUltPlayer) > 0) lines++;
                        return lines;
                    }
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }
        private bool DrawComboCounterUI()
        {
            var config = ModContent.GetInstance<ParryConfig>().Combo;
            if (!config.EnableComboSystem || !config.ShowComboUI) return true;
            var player = Main.LocalPlayer;
            var parryPlayer = player.GetModPlayer<ParryPlayer>();
            if (parryPlayer.comboCount < config.MinComboForText) return true;
            string text = $"x{parryPlayer.comboCount}";
            
            Color color = (parryPlayer.comboCount >= config.MaxCombo) ? config.MaxComboTextColor : config.ComboTextColor;
            float scale = 1.5f;
            if (parryPlayer.comboTimer > 0 && parryPlayer.comboTimer < 60)
            {
                float alpha = (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 15f) * 0.5f + 0.5f;
                color *= alpha;
            }
            var font = FontAssets.MouseText.Value;
            Vector2 textSize = font.MeasureString(text) * scale;
            Vector2 position = Vector2.Zero;
            Vector2 origin = Vector2.Zero;
            switch (config.DisplayMode)
            {
                case ComboDisplayMode.AboveHead:
                    position = new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f - 48f);
                    origin = textSize / 2f;
                    InitializeReflection();
                    int classUltLines = GetClassUltLineCount(player);
                    if (classUltLines > 0)
                    {
                        position.Y -= (30f * classUltLines);
                    }
                    if (player.breath < player.breathMax || player.lavaTime < player.lavaMax)
                    {
                        position.Y -= 32f;
                    }
                    break;
                case ComboDisplayMode.ScreenTop:
                    position = new Vector2(Main.screenWidth / 2f, 100f);
                    origin = textSize / 2f;
                    break;
                case ComboDisplayMode.Custom:
                    position = new Vector2(Main.screenWidth - 300 - 15, 80f);
                    origin = new Vector2(textSize.X, textSize.Y / 2f);
                    break;
            }
            position.X += config.HorizontalOffset;
            position.Y += config.VerticalOffset;
            Terraria.Utils.DrawBorderStringFourWay(Main.spriteBatch, font, text, position.X, position.Y, color, Color.Black, origin, scale);
            return true;
        }
    }
}