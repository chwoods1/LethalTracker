using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.PlayerLoop;

namespace LethalTracker.Patches
{
    [HarmonyPatch(typeof(StartMatchLever))]
    class StartMatchLeverPatch
    {
        [HarmonyPatch("PullLeverAnim")]

        [HarmonyPostfix]
        static public void missionStart()
        {
            LethalTracker.mls.LogInfo("the start lever has been pulled.");
            GameRecord.setStartTime();
        }
    }
}
