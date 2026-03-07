using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LethalTracker.Patches.Enimsd
{
    [HarmonyPatch(typeof(RedLocustBees))]
    internal class RedLocustBeesPatch
    {
        [HarmonyPatch("BeeKillPlayerOnLocalClient")]
        // harmony postfix/ pre fix tells when the code will run, before or after
        [HarmonyPostfix]
        static void patchBeeKillPlayerOnLocalClient()
        {
            GameRecord.recentHitTime = DateTime.Now;
            GameRecord.recentHit = "RedLocustBees";
        }
    }
}
