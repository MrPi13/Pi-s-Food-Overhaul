using System;
using BepInEx;
using BepInEx.Logging;
using CUCoreLib.ContentReload;
using CUCoreLib.Data;
// Used for CUCoreLib features. Remove if you don't use any of said features :)
using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using CUCoreLib.Saving;
using HarmonyLib;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
//using MonoMod.RuntimeDetour;
using UnityEngine;
using static UnityEngine.Random;
using UnityEngine.Timeline;
using static UnityEngine.EventSystems.EventTrigger;
using static UnityEngine.Debug;
//using Newtonsoft.Json.Linq;
namespace ModNamespace
{
    [BepInPlugin(ModGUID, ModName, ModVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string ModGUID = "MrPi13.PisFoodOverhaul";
        public const string ModName = "Pi's Food Overhaul";
        public const string ModVersion = "29.11.26";

        public static new ManualLogSource Logger;
        private readonly Harmony _harmony = new(ModGUID);
        public static Plugin Instance { get; private set; } = null!;
        public AuxiliaryScript Helper = new AuxiliaryScript();
        void Awake()
        {
            Logger = base.Logger;
            Instance = this;
            Logger.LogInfo($"Plugin {ModName} is loaded!");
            AuxiliaryScript Helper = new AuxiliaryScript();
            ContainersScript ContainersScript = new ContainersScript();
            DrinksScript DrinksScript = new DrinksScript();
            MeatsScript MeatsScript = new MeatsScript();
            NaturalsScript NaturalsScript = new NaturalsScript();
            PastriesScript PastriesScript = new PastriesScript();
            JamsScript JamsScript = new JamsScript();
            RecipesScript RecipesScript = new RecipesScript();
            SweetsScript SweetsScript = new SweetsScript();
            ContainersScript.AddContainers();
            DrinksScript.AddDrinks();
            MeatsScript.AddMeats();
            NaturalsScript.AddNaturals();
            PastriesScript.AddPastries();
            JamsScript.AddJams();
            RecipesScript.AddRecipes();
            SweetsScript.AddSweets();
            Logger.LogInfo("Pi's Food Overhaul: Items, Recipes and Tags have been loaded!");
            _harmony.PatchAll();
        }
        void Start()
        {
            StartCoroutine(Helper.AddTagsWhenReady());
            var target = AccessTools.Method(typeof(PlayerCamera), nameof(PlayerCamera.RefreshRecipeList));
        }

        void OnDestroy()
        {
            _harmony?.UnpatchSelf();
            Instance = null!;
        }
    }
}