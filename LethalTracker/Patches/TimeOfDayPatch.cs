using GameNetcodeStuff;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LethalTracker.Patches
{
    [HarmonyPatch(typeof(TimeOfDay))]
    internal class TimeOfDayPatch
    {
        [HarmonyPatch("SetNewProfitQuota")]
        [HarmonyPostfix]
        static public void QuotaFulfilled(ref int ___timesFulfilledQuota)
        {
            LethalTracker.mls.LogInfo("Quota fulfilled. " + ___timesFulfilledQuota);
            GameRecord.quotasFinished = ___timesFulfilledQuota;
        }

        // Sets the quota to be very low for testing purpose
        /*[HarmonyPatch("Update")]
        [HarmonyPostfix]
        static public void UpdatePatch(ref int ___profitQuota)
        {
            ___profitQuota = 10;
        }*/
    }
}
