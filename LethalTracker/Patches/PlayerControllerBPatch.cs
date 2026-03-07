using GameNetcodeStuff;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LethalTracker.Patches
{
    [HarmonyPatch(typeof(PlayerControllerB))]
    internal class PlayerControllerBPatch
    {
        [HarmonyPatch("Update")]
        // harmony postfix/ pre fix tells when the code will run, before or after
        [HarmonyPostfix]
        static void patchUpdate(ref float ___sprintMeter, ref Boolean ___isPlayerDead)
        {
            //___sprintMeter = 1f;
            if (!GameRecord.deadQuestionMark && ___isPlayerDead)
            {
                LethalTracker.mls.LogInfo("Calcuate Time Alive");
                GameRecord.deadQuestionMark = true;
                GameRecord.calculateTimeAlive();
            }
        }

        [HarmonyPatch("PlayFootstepLocal")]
        [HarmonyPostfix]
        static void patchFootstep()
        {
            GameRecord.stepsTaken++;
            //LethalTracker.mls.LogInfo("Footstep played");
        }
    }


}
