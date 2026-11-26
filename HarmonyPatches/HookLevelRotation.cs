using HarmonyLib;

namespace Camera2.HarmonyPatches {
#if LEGATO_BEFORE_MULTIPLAYER
	[HarmonyPatch(typeof(EnvironmentSpawnRotation), nameof(EnvironmentSpawnRotation.Start))]
#else
	[HarmonyPatch(typeof(EnvironmentSpawnRotation), nameof(EnvironmentSpawnRotation.OnEnable))]
#endif
	static class HookLevelRotation {
		public static EnvironmentSpawnRotation Instance { get; private set; }
		static void Postfix(EnvironmentSpawnRotation __instance) {
#if DEBUG
			Plugin.Log.Info("Got EnvironmentSpawnRotation instance");
#endif
			Instance = __instance;
		}
	}
}
