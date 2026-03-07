using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using GameNetcodeStuff;
using HarmonyLib;

namespace LethalTracker.Patches
{
    [HarmonyPatch(typeof(PlayerControllerB), "SetItemInElevator")]
    internal class SetItemInElevatorPatch
    {
        static bool Prefix(PlayerControllerB __instance, bool droppedInShipRoom, bool droppedInElevator, GrabbableObject gObject)
        {
            try
            {
                // Sanity checking
                if (gObject == null) return true;
                if (gObject.itemProperties == null) return true;
                if (gObject.itemProperties.isScrap == false) return true;
                if (string.IsNullOrEmpty(gObject.itemProperties.name)) return true;
                if (gObject.isInShipRoom == droppedInShipRoom) return true;
                if (gObject.scrapPersistedThroughRounds) return true;

                if (!droppedInShipRoom)
                {
                    if (ShipTracker.ShipGatheredItems.Exists(x => x.Id == gObject.itemProperties.itemId && x.ItemName == gObject.itemProperties.itemName))
                    {
                        ShipTracker.ShipGatheredItems.Remove(ItemTracker.PlayerGatheredItems.Find(x => x.Id == gObject.itemProperties.itemId && x.ItemName == gObject.itemProperties.itemName));
                    }
                    LethalTracker.mls.LogInfo($"Dropped {gObject.itemProperties.name} worth {gObject.scrapValue}");
                    return true;
                }
                if (!ShipTracker.ShipGatheredItems.Exists(x => x.Id == gObject.itemProperties.itemId && x.ItemName == gObject.itemProperties.itemName && x.ItemValue == gObject.scrapValue))
                {
                    GatheredItem item = new GatheredItem
                    {
                        Id = gObject.itemProperties.itemId,
                        ItemName = gObject.itemProperties.itemName,
                        ItemValue = gObject.scrapValue,
                        ScrapWorth = gObject.itemProperties.creditsWorth,
                        CollectedAt = ItemTracker.PlayerGatheredItems.Find(x => x.Id == gObject.itemProperties.itemId && x.ItemName == gObject.itemProperties.itemName).CollectedAt
                    };
                    ShipTracker.ShipGatheredItems.Add(item);
                };
            }
            catch (Exception e)
            {
                LethalTracker.mls.LogInfo($"Error in Prefix function of SetItemInElevatorPatch: {e.Message}");
            }
            return true;
        }
    }
}