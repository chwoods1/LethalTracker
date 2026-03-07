using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LethalTracker.Patches
{
    [HarmonyPatch(typeof(DeadBodyInfo))]
    internal class DeadBodyInfoPatch
    {
        [HarmonyPatch("Start")]
        [HarmonyPrefix]
        static void patchStart(ref int ___causeOfDeath, ref int ___playerObjectId)
        {
            LethalTracker.mls.LogInfo("Player Died:");
            LethalTracker.mls.LogInfo(___playerObjectId);
            LethalTracker.mls.LogInfo(StartOfRound.Instance.thisClientPlayerId);
            if (___playerObjectId == StartOfRound.Instance.thisClientPlayerId)
            {
                LethalTracker.mls.LogInfo("You Died");
                switch (___causeOfDeath)
                {
                    //Bludgeoning
                    case 1:
                        GameRecord.causeOfDeath = "Player";
                        break;

                    //Gravity
                    case 2:
                        GameRecord.causeOfDeath = "Gravity";
                        if ((DateTime.Now - GameRecord.recentHitTime).TotalMilliseconds <= 4000) { GameRecord.youPushedMe = GameRecord.recentHit; }
                        break;

                    //Blast
                    //TODO: Cruiser, Easter egg, Angry Pancake, Jetpack
                    case 3:
                        GameRecord.causeOfDeath = "Blast";
                        if ((DateTime.Now - GameRecord.recentHitTime).TotalMilliseconds <= 4000) { GameRecord.youPushedMe = GameRecord.recentHit; }
                        break;

                    //Stragulation
                    case 4:
                        GameRecord.causeOfDeath = "FlowerMan";
                        break;

                    //Suffocation
                    case 5:
                        GameRecord.causeOfDeath = GameRecord.recentHit;
                        break;

                    //Mauling
                    case 6:
                        GameRecord.causeOfDeath = GameRecord.recentHit;
                        break;

                    //Gunshots
                    //TODO: Player, Nutcracker, Turret
                    case 7:
                        GameRecord.causeOfDeath = "Shot";
                        break;

                    //Crushing
                    case 8:
                        GameRecord.causeOfDeath = "Crushed";
                        break;

                    //Drowning
                    case 9:
                        GameRecord.causeOfDeath = "Drowning";
                        if ((DateTime.Now - GameRecord.recentHitTime).TotalMilliseconds <= 14000) { GameRecord.youPushedMe = GameRecord.recentHit; }
                        break;

                    //Abandoned
                    case 10:
                        GameRecord.causeOfDeath = "Abandoned";
                        break;

                    //Electrocution
                    case 11:
                        if (GameRecord.recentHit == "RedLocustBees" && (DateTime.Now - GameRecord.recentHitTime).TotalMilliseconds <= 1000)
                        {
                            GameRecord.causeOfDeath = "RedLocustBees";
                            break;
                        }
                        GameRecord.causeOfDeath = "Lightning";
                        break;

                    //Burning
                    case 12:
                        GameRecord.causeOfDeath = "RadMech";
                        break;

                    //Stabbing
                    //TODO: Player, Butler
                    case 13:
                        GameRecord.causeOfDeath = "Butler";
                        break;

                    //Fan
                    case 14:
                        GameRecord.causeOfDeath = "Fan";
                        break;

                    //Inerita
                    case 15:
                        GameRecord.causeOfDeath = "CompanyCruiser";
                        break;

                    //Snipped
                    case 16:
                        GameRecord.causeOfDeath = "ClaySurgeon";
                        break;

                    default:
                        GameRecord.causeOfDeath = "Unknown";
                        break;
                }
            }
        }
    }
}
