namespace LowVisibility.Helper
{
    public class NightVisionHelper
    {

        public static void EnableNightVisionMode()
        {
            Mod.Log.Info?.Log($"Enabling night vision mode.");   
            ModState.IsNightVisionMode = true;
        }

        public static void DisableNightVisionMode()
        {
            Mod.Log.Info?.Log($"Disabling night vision mode.");
            ModState.IsNightVisionMode = false;
        }
    }
}
