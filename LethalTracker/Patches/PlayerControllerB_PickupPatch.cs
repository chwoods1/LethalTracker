using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using GameNetcodeStuff;

namespace LethalTracker.Patches
{
    [HarmonyPatch(typeof(PlayerControllerB), "GrabObject")]
    internal class PlayerControllerB_PickupPatch
    {
        [HarmonyPrefix]
        static void Prefix(PlayerControllerB __instance)
        {
            try
            {
                var objGrabbed = (GrabbableObject)AccessTools.Field(typeof(PlayerControllerB), "currentlyGrabbingObject").GetValue(__instance);
                if (objGrabbed != null)
                {
                    if ((!ItemTracker.PlayerGatheredItems.Exists(x => x.Id == objGrabbed.itemProperties.itemId && x.ItemName == objGrabbed.itemProperties.itemName && x.ItemValue == objGrabbed.scrapValue)) && (objGrabbed.itemProperties.isScrap))
                    {

                        GatheredItem item = new GatheredItem
                        {
                            Id = objGrabbed.itemProperties.itemId,
                            ItemName = objGrabbed.itemProperties.itemName,
                            ItemValue = objGrabbed.scrapValue,
                            ScrapWorth = objGrabbed.itemProperties.creditsWorth,
                            CollectedAt = DateTime.Now
                        };
                        LethalTracker.mls.LogInfo($"Picked up item worth: {item.ItemValue}");
                        ItemTracker.PlayerGatheredItems.Add(item);
                        GameRecord.scrapUpTotal += objGrabbed.scrapValue;
                    }
                }
            }
            catch (Exception e) 
            {
                LethalTracker.mls.LogInfo($"Error in PickupPatch Prefix: {e.Message}");
            }
        }
    }
}
