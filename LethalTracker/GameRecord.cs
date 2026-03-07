using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.Rendering;


namespace LethalTracker
{
    [System.Serializable]
    public class GameRecordData
    {
        public string steamID;
        public int stepsTaken;
        public int timeAlive;
        public int timesScanned;
        public int scrapUpTotal;
        public int scrapToShip;
        public string levelName;
        public int daysPlayed;
        public int quotasFinished;
        public string causeOfDeath;
        public string youPushedMe;
        public string roundID;
        public string moonSeed;
        public string weather;
    }
    public static class GameRecord
    {
        //Cause of death
        public static string causeOfDeath = "None";
        public static string youPushedMe = "None";
        public static string recentHit = "None";
        public static DateTime recentHitTime = DateTime.Now;

        public static int clientID = 0;

        //Killing
        public static string recentKill = "None";
        public static DateTime recentKillTime = DateTime.Now;

        //Time Alive
        public static bool deadQuestionMark = false;
        public static ulong timeAlive = 0;

        
        public static string roundID;
        public static string moonSeed;
        public static int timesScanned = 0;
        public static DateTime startTime = DateTime.Now;
        public static int scrapUpTotal = 0;
        public static int scrapToShip = 0;
        public static int quotasFinished = 0;
        public static int stepsTaken = 0;
        public static string steamID = "";
        public static int daysPlayed = 0;
        public static string levelName = "";
        public static string weather;
        public static ManualLogSource mls = new ManualLogSource(LethalTracker.modGUID);

        public static void calculateTimeAlive()
        {
            DateTime curTime = DateTime.Now;
            TimeSpan alive = curTime - startTime;
            GameRecord.timeAlive = (ulong)alive.TotalMilliseconds;
        }

        // Should run at the start of the mission (StartMatchLever)
        public static void setStartTime()
        {
            startTime = DateTime.Now;
        }

        public static void reset()
        {
            causeOfDeath = "None";
            youPushedMe = "None";
            recentHit = "None";

            DateTime startTime = DateTime.Now;
            timeAlive = 0;
            scrapUpTotal = 0;
            scrapToShip = 0;
            stepsTaken = 0;
            deadQuestionMark = false;
            timesScanned = 0;
            ShipTracker.ShipGatheredItems.Clear();
            ItemTracker.PlayerGatheredItems.Clear();
        }

        public static async void serialize()
        {
            if (!deadQuestionMark)
            {
                calculateTimeAlive();
            }

            var data = new GameRecordData
            {
                steamID = steamID,
                stepsTaken = stepsTaken,
                timeAlive = (int)(timeAlive / 1000.0),
                timesScanned = timesScanned,
                scrapUpTotal = scrapUpTotal,
                scrapToShip = scrapToShip,
                levelName = levelName,
                daysPlayed = daysPlayed,
                quotasFinished = quotasFinished,
                causeOfDeath = causeOfDeath,
                roundID = roundID,
                moonSeed = moonSeed,
                weather = weather,
            };
            try
            {
                string output = JsonUtility.ToJson(data);

                HttpClient client = new HttpClient();
                StringContent content = new StringContent(output);
                HttpResponseMessage response = await client.PostAsync("http://47.6.17.220:2000/api/submit/", content);
                LethalTracker.mls.LogInfo(output);

                if (response.IsSuccessStatusCode)
                {
                    LethalTracker.mls.LogInfo($"Game Record has been sent.");
                }
                else
                {
                    LethalTracker.mls.LogInfo($"Game Record failed to save: {response.StatusCode}");
                    string body = await response.Content.ReadAsStringAsync();
                    LethalTracker.mls.LogInfo($"Response: {body}");
                }
            }
            catch (Exception e)
            {
                LethalTracker.mls.LogInfo($"Error for sending GameRecord: {e.Message}");
            }

        }

    }
}
