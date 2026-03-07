using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using LethalTracker.Patches;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace LethalTracker
{
    // modifier
    [BepInPlugin(modGUID, modName, modVersion)]
    public class LethalTracker : BaseUnityPlugin
    {
        // this needs to be unique from every other mod
        public const string modGUID = "LethalStats";
        private const string modName = "Lethal Stats";
        // 3 places (1.0.0) used for thunderstore version
        private const string modVersion = "1.0.0";

        private readonly Harmony harmony = new Harmony(modGUID);

        // This is an instance of our mod that can be used in other patches/ classes
        private static LethalTracker Instance;

        // Declare the ManualLogSource field inside the class
        public static ManualLogSource mls;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            mls = BepInEx.Logging.Logger.CreateLogSource(modGUID);

            mls.LogInfo($"{modName} has been loaded :");

            harmony.PatchAll();
        }
    }
}
