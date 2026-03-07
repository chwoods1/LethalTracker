using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LethalTracker.Patches
{
    [HarmonyPatch(typeof(JesterAI))]
    internal class JesterAIPatch
    {
        [HarmonyPatch("OnCollideWithPlayer")]
        // harmony postfix/ pre fix tells when the code will run, before or after
        [HarmonyPostfix]
        static void patchOnCollideWithPlayer()
        {
            GameRecord.recentHitTime = DateTime.Now;
            GameRecord.recentHit = "Jester";
        }
    }
}
