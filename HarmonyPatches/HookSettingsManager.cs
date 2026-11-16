using HarmonyLib;
using System.Reflection;

namespace Camera2.HarmonyPatches {
    [HarmonyPatch]
    static class HookSettingsManager {
        public static bool useDepthTexture { get; private set; }
        [HarmonyTargetMethod]
        static MethodBase TargetMethod() => Legato.Rendering.CameraNativeContext.DepthInit;
        [HarmonyPostfix]
        static void Postfix(object __instance, object[] __args) {
            useDepthTexture = Legato.Rendering.CameraNativeContext.DepthEnabled(__instance, __args);
        }
    }
}
