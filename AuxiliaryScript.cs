using System;
using System.Collections;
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
using CUCoreLib.Patches;

namespace ModNamespace
{
    
    public class AuxiliaryScript
    {

        public IEnumerator AddTagsWhenReady()
        {
            Plugin.Logger.LogInfo("[TagMaker] Waiting for Item.GlobalItems...");

            while (Item.GlobalItems == null)
            {
                yield return null;
            }

            Plugin.Logger.LogInfo(
                $"[TagMaker] Item.GlobalItems is ready! " +
                $"Found {Item.GlobalItems.Count} items."
            );

            AddTags();
            AddCraftingQualities();
        }

        public void AddCraftingQualities()
        {
            var craftingQualities = new Dictionary<string, CraftingQuality>
            {
                { "candybar", new CraftingQuality("sweet", 3f) },
                { "sap", new CraftingQuality("sweet", 1f) },
                { "hardcandy", new CraftingQuality("sweet", 4f) },
                { "cereal", new CraftingQuality("sweet", 5f) },
                { "chocolatebar", new CraftingQuality("sweet", 3f) },
                { "cookies", new CraftingQuality("sweet", 2f) },
                { "helluce", new CraftingQuality("spicy", 1f) },
                { "spicevineleaf", new CraftingQuality("spicy", 3f) },
                { "chocolatesauce", new CraftingQuality("syrup", 5f) },
                { "sap", new CraftingQuality("syrup", 1f) },
            };

            foreach (var entry in craftingQualities)
            {
                AddCraftingQuality(entry.Key, entry.Value);
            }
        }

        private void AddCraftingQuality(
            string key,
            CraftingQuality quality)
        {
            if (Item.GlobalItems.TryGetValue(key, out ItemInfo itemInfo))
            {
                if (itemInfo.qualities == null)
                {
                    itemInfo.qualities = new List<CraftingQuality>();
                }

                itemInfo.qualities.Add(quality);

                Item.GlobalItems[key] = itemInfo;

                Plugin.Logger.LogInfo(
                    $"[QualityMaker] Added crafting quality to '{key}'."
                );
            }
            else
            {
                Plugin.Logger.LogInfo(
                    $"[QualityMaker] Failed to find '{key}' in Item.GlobalItems."
                );
            }
        }

        public static void SetBiteIcon(Item item, Sprite sprite)
        {
            if (item == null || sprite == null)
                return;

            Type patchType = null;

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                patchType = assembly.GetType(
                    "CUCoreLib.Patches.ItemRegistryPatches"
                );

                if (patchType != null)
                    break;
            }

            if (patchType == null)
            {
                Plugin.Logger.LogError(
                    "[ToastIcon] Could not find CUCoreLib.Patches.ItemRegistryPatches!"
                );
                return;
            }

            MethodInfo method = patchType.GetMethod(
                "SetRuntimeIconOverride",
                BindingFlags.Static |
                BindingFlags.NonPublic
            );

            if (method == null)
            {
                Plugin.Logger.LogError(
                    "[ToastIcon] Could not find SetRuntimeIconOverride!"
                );
                return;
            }

            method.Invoke(null, new object[]
            {
                item,
                sprite
            });

            Plugin.Logger.LogInfo(
                "[ToastIcon] Successfully applied Toast icon override!"
            );
        }

        public void AddTags()
        {
            string[] ingredientKeys = new[]
            {
                "animalflesh",
                "applejuice",
                "aquapple",
                "banana",
                "blobflesh",
                "bread",
                "browncap",
                "cactusflesh",
                "chocolatebar",
                "chocolatemilk",
                "coffee",
                "driedfoliage",
                "foliage",
                "foliagemeal",
                "geofruit",
                "helluce",
                "internalorgans",
                "ketchup",
                "milk",
                "mushpear",
                "paprikash",
                "pemmican",
                "popfruit",
                "bulbskin",
                "rosepod",
                "ryebulb",
                "ryeflour",
                "stonefruitopen",
                "experimentflesh",
                //modded items start here
                "geojam",
                "bananamash",
                "suspiciousjam",
                "numbingjam",
                "poppingjam",
                "cactusjam",
                "stonefruitjam",
                "toast",
                "bananamashtoast",
                "suspiciousjamtoast",
                "numbingjamtoast",
                "poppingjamtoast",
                "cactusjamtoast",
                "stonefruitjamtoast",
                "mincedmeat",
                "kebab",
                "beefjerky",
                "sausage",
                "bloodsausage",
                "rawsugar",
                "refinedsugar",
                //1.0 items start here:
                "redfoliage",
                "frigiantfruit",
                "spicevineleaf",
                "spicevineleaf",
                "funguschunk",
                "bunchunk",
                "heatfernsponge",
                "candybar",
                "hardcandy",
                "chocolatebar",
                "cereal",
                "cookies",
                "mushtail",
            };

            foreach (string key in ingredientKeys)
            {
                AddIngredientTag(key);
            }
        }

        private void AddIngredientTag(string key)
        {
            if (Item.GlobalItems.TryGetValue(key, out ItemInfo itemInfo))
            {
                string[] existingTags = (itemInfo.tags ?? "")
                    .Split(',')
                    .Select(tag => tag.Trim())
                    .Where(tag => !string.IsNullOrEmpty(tag))
                    .ToArray();

                if (!existingTags.Contains(
                    "ingredient",
                    StringComparer.OrdinalIgnoreCase))
                {
                    itemInfo.tags = string.Join(
                        ",",
                        existingTags.Concat(new[] { "ingredient" })
                    );

                    Item.GlobalItems[key] = itemInfo;
                }

                Plugin.Logger.LogInfo(
                    $"[TagMaker] {key} tags are now: '{itemInfo.tags}'"
                );
            }
            else
            {
                Plugin.Logger.LogInfo(
                    $"[TagMaker] Failed to find '{key}' in Item.GlobalItems."
                );
            }
        }
    }
}