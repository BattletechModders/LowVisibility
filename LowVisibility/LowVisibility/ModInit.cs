using HBS.Logging;
using IRTweaks.Modules.UI;
using LowVisibility.Integration;
using ModTek.Public;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace LowVisibility
{

    public class Mod
    {
        public const string HarmonyPackage = "us.frostraptor.LowVisibility";

        public static NullableLogger Log = NullableLogger.GetLogger("LowVisibility", NullableLogger.TraceLogLevel);
        public static NullableLogger ActorStateLog = NullableLogger.GetLogger("LowVisibility-ActorState", NullableLogger.TraceLogLevel);
        public static NullableLogger EffectsLog = NullableLogger.GetLogger("LowVisibility-Effects", NullableLogger.TraceLogLevel);
        public static NullableLogger ToHitLog = NullableLogger.GetLogger("LowVisibility-ToHit", NullableLogger.TraceLogLevel);
        public static NullableLogger UILog = NullableLogger.GetLogger("LowVisibility-UI", NullableLogger.TraceLogLevel);

        public static string ModDir;
        public static ModConfig Config;
        public static ModText LocalizedText;

        public static string CampaignSeed;
        public static readonly Random Random = new();

        public static void Init(string modDirectory)
        {
            ModDir = modDirectory;
            Log.Debug?.Log($"ModDir is:{modDirectory}");

            try
            {
                string settingsFile = Path.Combine(modDirectory, "settings.json");
                using StreamReader reader = new(settingsFile);
                string settingsText = reader.ReadToEnd();
                Mod.Config = JsonConvert.DeserializeObject<ModConfig>(settingsText);
            }
            catch (Exception e)
            {
                Mod.Config = new ModConfig();
                Log.Warning?.Log($"Failed to read settings file!", e);
            }
            Mod.Config.Init();
            Mod.Config.LogConfig();

            Assembly asm = Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(asm.Location);
            Log.Info?.Log($"Assembly version: {fvi.FileVersion}");

            // Read localization
            string localizationPath = Path.Combine(ModDir, "./localized_text.json");
            try
            {
                string jsonS = File.ReadAllText(localizationPath);
                Mod.LocalizedText = JsonConvert.DeserializeObject<ModText>(jsonS);
            }
            catch (Exception e)
            {
                Mod.LocalizedText = new ModText();
                Log.Error?.Log($"Failed to read localizations from: {localizationPath} due to error!", e);
            }

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), HarmonyPackage);
        }

        public static void FinishedLoading()
        {
            Mod.Log.Info?.Log(" == LowVisibility FinishedLoading invoked");
            // Hook all toHit modifiers
            Mod.Log.Info?.Log(" --- Registering CAC ToHit modifiers");
            CACToHitHooks.RegisterToHitModifiers();

            if (Mod.Config.Integrations.IRTweaks.CombatLogNames != CombatLogIntegration.NONE)
            {
                Mod.Log.Info?.Log(" --- Registering UnitName modifiers");
                CombatLog.RegisterUnitNameModifier(CombatLogIntegration.LowVisibilityCombatLogUnitNameModifier);

                Mod.Log.Info?.Log(" --- Registering PilotName modifiers");
                CombatLog.RegisterPilotNameModifier(CombatLogIntegration.LowVisibilityCombatLogPilotNameModifier);
            }
        }

    }
}
