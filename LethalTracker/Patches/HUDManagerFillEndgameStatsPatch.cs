using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace LethalTracker.Patches
{
    [HarmonyLib.HarmonyPatch(typeof(HUDManager))]
    [HarmonyLib.HarmonyPatch("FillEndGameStats")]
    class HUDManagerFillEndgameStatsPatch
    {
        public static void Prefix()
        {
            try
            {
                var instance = StartOfRound.Instance;
                var clientID = instance.thisClientPlayerId;

                SelectableLevel curLevel = instance.currentLevel;
                if (curLevel != null)
                {
                    GameRecord.levelName = curLevel.sceneName;
                }

                var curHostId = instance.allPlayerScripts[0].playerClientId;
                var curHostSteamId = instance.allPlayerScripts[curHostId].playerSteamId;
                var allPlayerSteamIds = instance.allPlayerScripts.Select(x => x.playerSteamId).OrderByDescending(x => x).ToList();
                var allPlayerSteamIdsString = string.Join(",", allPlayerSteamIds);
                var roundString = $"{curHostSteamId.ToString()},{allPlayerSteamIdsString}{instance.randomMapSeed.ToString()}";
                
                //sha256 hash the rouhndString
                byte[] data = Encoding.UTF8.GetBytes(roundString);

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(data);
                    StringBuilder hashString = new StringBuilder();
                    foreach (byte b in hashBytes)
                    {
                        hashString.Append(b.ToString("x2"));
                    }
                    GameRecord.roundID = hashString.ToString();
                }

                //if (instance.localPlayerController.isPlayerDead)
                //{
                //    var causeOfDeath = Coroner.API.GetCauseOfDeath(instance.localPlayerController);
                //    if (causeOfDeath != null)
                //    {
                //        GameRecord.causeOfDeath = causeOfDeath.ToString();
                //    }
                //}

                GameRecord.weather = instance.currentLevel.currentWeather.ToString();
                GameRecord.moonSeed = instance.randomMapSeed.ToString();
                GameRecord.steamID = instance.allPlayerScripts[clientID].playerSteamId.ToString();
                UpdateScrapOnShip();
                GameRecord.daysPlayed++;
                LethalTracker.mls.LogInfo($"Steam id: {GameRecord.steamID}");
                GameRecord.serialize();
                GameRecord.reset();
            }
            catch (Exception e)
            {
                Debug.Log(e.Message);
            }
        }
        public static void UpdateScrapOnShip()
        {
            try
            {
                GameRecord.scrapToShip = ShipTracker.ShipGatheredItems.Sum(scrap => scrap.ItemValue);
            }
            catch (Exception e)
            {
                Debug.Log(e.Message);
            }
        }
    }
}
