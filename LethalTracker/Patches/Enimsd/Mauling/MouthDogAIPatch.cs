using GameNetcodeStuff;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LethalTracker.Patches
{
    [HarmonyPatch(typeof(MouthDogAI))]
    internal class MouthDogAIPatch
    {
        [HarmonyPatch("OnCollideWithPlayer")]
        // harmony postfix/ pre fix tells when the code will run, before or after
        [HarmonyPostfix]
        static void patchOnCollideWithPlayer()
        {
            LethalTracker.mls.LogInfo("Touched MouthDog");
            GameRecord.recentHitTime = DateTime.Now;
            GameRecord.recentHit = "MouthDog";
        }
    }
}