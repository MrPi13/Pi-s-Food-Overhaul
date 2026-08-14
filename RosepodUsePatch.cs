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
    [HarmonyPatch(typeof(Body), "UseItem")]
    public static class RosepodUsePatch
    {
        static void Postfix(Body __instance, Item item)
        {
            if (item == null || item.id != "rosepod")
                return;

            Item roseskin = Utils.Create(
                "roseskin",
                __instance.transform.position,
                45f
            ).GetComponent<Item>();

            __instance.PickUpItem(
                roseskin,
                1,
                false
            );
        }
    }
}