using Camera2.Utils;
using HarmonyLib;
using UnityEngine;

namespace Camera2.HarmonyPatches {
	[HarmonyPatch]
	static class TransparentWalls {
        [HarmonyTargetMethod]
        static System.Reflection.MethodBase TargetMethod() => Legato.Rendering.CameraNativeContext.ObstacleProperties;
        [HarmonyPostfix]
		static void Postfix(Transform ____obstacleCore, ParametricBoxFakeGlowController ____obstacleFakeGlow, MaterialPropertyBlockController[] ____materialPropertyBlockControllers) {
			if(HookLeveldata.hasCustomWallVisuals)
				return;

			if(____obstacleCore != null) {
				// No-Bloom inner wall texture thingy
				if(____obstacleFakeGlow != null && ____obstacleFakeGlow.enabled == true) {
					____obstacleFakeGlow.gameObject.layer = (int)VisibilityLayers.Walls;

					// This is PROBABLY not perfect, we'll have to see if this breaks at some point
					if(____materialPropertyBlockControllers.Length > 1)
						SetTextureLayer(____materialPropertyBlockControllers[1].gameObject);
				}

				SetTextureLayer(____obstacleCore.gameObject);
			}

			//____obstacleFakeGlow.enabled = false;
		}

		static void SetTextureLayer(GameObject target) {
			// HD cores must draw in the displacement pass after its screen capture.
			if(target.layer != WallTextureLayers.ScreenDisplacement)
				target.layer = (int)VisibilityLayers.WallTextures;
		}

		public static void MakeWallsOpaqueForMainCam() {
			var a = Camera.main;
			if(a != null) {
#if DEBUG
				Plugin.Log.Info("Made walls opaque for main cam!");
#endif
				a.cullingMask |= (int)WallTextureLayers.Mask;
			}
		}
	}
}
