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
using UnityEngine.Timeline;
using static UnityEngine.Debug;
using static UnityEngine.EventSystems.EventTrigger;
//using Newtonsoft.Json.Linq;

namespace ModNamespace
{
    [HarmonyPatch(typeof(Item), "SetupItems")]
    public static class MultiplayerCompatibilityPatch
    {
        static void Postfix()
        {
            Plugin.Logger.LogInfo(
                "[TagMaker] Item.SetupItems() finished. Reapplying item modifications..."
            );

            Plugin.Instance.Helper.AddTags();
            Plugin.Instance.Helper.AddCraftingQualities();
        }
    }
}
