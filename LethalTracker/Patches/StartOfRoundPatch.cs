using GameNetcodeStuff;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LethalTracker.Patches
{
    [HarmonyPatch(typeof(StartOfRound))]
    internal class StartOfRoundPatch
    {
        [HarmonyPatch("ReviveDeadPlayers")]
        // harmony postfix/ pre fix tells when the code will run, before or after
        [HarmonyPrefix]
        static void patchReviveDeadPlayers()
        {
            if (GameRecord.deadQuestionMark)
            {
                GameRecord.calculateTimeAlive();
                GameRecord.reset();
            }
        }
    }
}