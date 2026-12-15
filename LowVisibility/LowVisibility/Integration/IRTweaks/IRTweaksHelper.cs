using System.Diagnostics;

namespace LowVisibility.Integration.IRTweaks
{
    public static class IRTweaksHelper
    {
        public static void LogIfEnabled(string message)
        {
            Mod.Log.Trace?.Log($"[IRTweaks-CombatLog][{GetMethod()}] {message}");

            if (Mod.Config.Integrations.IRTweaks.EnableLogging) 
                Mod.Log.Info?.Log($"[IRTweaks-CombatLog][{GetMethod()}] {message}");
        }

        private static string GetMethod()
        {
            StackFrame stackFrame = new(2);
            return $"{stackFrame.GetMethod().DeclaringType.Name}-{stackFrame.GetMethod().Name}";
        }
    }
}
