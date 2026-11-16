using Camera2.Managers;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;

namespace Camera2.HarmonyPatches {
	[HarmonyPatch(typeof(MainSystemInit), nameof(MainSystemInit.Init))]
	static class GlobalFPSCap {
		static void Postfix() => ApplyFPSCap();

		static bool isOculus = false;
		static bool isOculusUserPresent = false;

		//public static void Init() {
			/*
			 * On VRMode Oculus, when you take off the headset the game ends up in an uncapped FPS state,
			 * this makes sure to apply an FPS cap when the headset is taken off
			 */
			/*if(!OVRPlugin.initialized)
				return;

			isOculus = true;

			Task.Run(delegate () {
				for(; ; ) {
					var newPresentState = OVRPlugin.userPresent;

					if(newPresentState != isOculusUserPresent) {
#if DEBUG
						Plugin.Log.Info(newPresentState ? "HMD mounted - Removing FPS cap" : "HMD unmounted - Applying FPS cap");
#endif
						ApplyFPSCap(newPresentState);

						isOculusUserPresent = newPresentState;
					}

					System.Threading.Thread.Sleep(isOculusUserPresent ? 2000 : 500);
				}
			});
		}*/

		public static XRDisplaySubsystem GetActiveVrDevice() {
			var xrDisplaySubsystems = new List<XRDisplaySubsystem>();
			Legato.Unity.DisplayCompatibility.GetDisplays(xrDisplaySubsystems);
			foreach(var xrDisplay in xrDisplaySubsystems) {
				if(xrDisplay.running)
					return xrDisplay;
			}
			return null;
		}

		public static void ApplyFPSCap() {
			float refreshRate = 0;
			GetActiveVrDevice()?.TryGetDisplayRefreshRate(out refreshRate);

			if(refreshRate == 0) {
                var displays = new List<XRDisplaySubsystem>();
                Legato.Unity.DisplayCompatibility.GetDisplays(displays);
                if(Legato.Unity.DisplayCompatibility.HasRunningDisplay(displays))
                    refreshRate = Legato.Unity.DisplayCompatibility.LegacyRefreshRate;
            }
            ApplyFPSCap(refreshRate != 0);
		}

		static void ApplyFPSCap(bool isHmdPresent) {
			QualitySettings.vSyncCount = 0;

			if(isHmdPresent && (!isOculus || isOculusUserPresent)) {
				Application.targetFrameRate = -1;
			} else {
				var Kapp = 30;

				var srr = Legato.Unity.DisplayCompatibility.RefreshRate(Screen.currentResolution);
				if(CamManager.cams?.Count > 0) {
					QualitySettings.vSyncCount = 1;
					Kapp = -1;

					foreach(var cam in CamManager.cams.Values.Where(x => x.gameObject.activeInHierarchy)) {
						if(cam.settings.FPSLimiter.fpsLimit <= 0 || cam.settings.FPSLimiter.fpsLimit == srr) {
							if(Kapp < srr)
								Kapp = (int)srr;
						} else if(Kapp < cam.settings.FPSLimiter.fpsLimit) {
							Kapp = cam.settings.FPSLimiter.fpsLimit;
							QualitySettings.vSyncCount = 0;
						}
					}
				} else {
					Kapp = (int)srr;
				}

				Application.targetFrameRate = Kapp;
			}
		}
	}
}
