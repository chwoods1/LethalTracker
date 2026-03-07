using GameNetcodeStuff;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LethalTracker.Patches
{
	[HarmonyPatch(typeof(HUDManager))]
	class HUDManagerPatch
	{
		[HarmonyPatch("PingScan_performed")]
		[HarmonyPostfix]
		static void patchPingScan_performed(ref float ___playerPingingScan)
		{
			if (___playerPingingScan == .3f) { GameRecord.timesScanned += 1; }

			//Tempory Logging
			LethalTracker.mls.LogInfo(" * * * * * STATS FROM PREV RUN * * * * * ");
            LethalTracker.mls.LogInfo("Time Alive   : " + GameRecord.timeAlive / 1000.0 + "s");
			LethalTracker.mls.LogInfo("Scans Preformed : " + GameRecord.timesScanned);
            LethalTracker.mls.LogInfo("\nMost Recent Touch : " + GameRecord.recentHit);
            LethalTracker.mls.LogInfo("Cause of Death : " + GameRecord.causeOfDeath);
			LethalTracker.mls.LogInfo("Assisted By : " + GameRecord.youPushedMe + "\n");
        }
	}
}