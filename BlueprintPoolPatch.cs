using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace ModNamespace
{
    public static class BlueprintPoolPatch
    {
        public const string CookbookId = "cookbook";

        public static readonly HashSet<string> CookbookOnly = new HashSet<string>
        {
            "pancake",
            "bread",
            "soup",
            "burger",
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

        public static readonly HashSet<string> NeverRoll = new HashSet<string> { "mercscarf" };

        public static bool IsBlueprintRecipe(Recipe r) =>
            r != null && r.result != null
            && !NeverRoll.Contains(r.result.id)
            && !CookbookOnly.Contains(r.result.id);

        public static bool IsCookbookRecipe(Recipe r) =>
            r != null && r.result != null
            && CookbookOnly.Contains(r.result.id);

        public static int RandomIndex(Func<Recipe, bool> filter)
        {
            List<int> pool = new List<int>();
            for (int i = 0; i < Recipes.recipes.Count; i++)
                if (filter(Recipes.recipes[i]))
                    pool.Add(i);
            return pool.Count == 0 ? -1 : pool[UnityEngine.Random.Range(0, pool.Count)];
        }
    }

    [HarmonyPatch(typeof(Recipes), nameof(Recipes.RandomRecipeIndex))]
    public static class BlueprintRandomRecipePatch
    {
        static bool Prefix(ref int __result)
        {
            int idx = BlueprintPoolPatch.RandomIndex(BlueprintPoolPatch.IsBlueprintRecipe);
            if (idx < 0)
                return true;
            __result = idx;
            return false;
        }
    }

    // Optional: only does anything if the cookbook prefab has a BlueprintScript
    [HarmonyPatch(typeof(BlueprintScript), "Awake")]
    public static class CookbookAwakePatch
    {
        static void Postfix(BlueprintScript __instance)
        {
            if (__instance.TryGetComponent(out Item item) && item.id == BlueprintPoolPatch.CookbookId)
            {
                int idx = BlueprintPoolPatch.RandomIndex(BlueprintPoolPatch.IsCookbookRecipe);
                if (idx >= 0)
                    __instance.recipeIndex = idx;
            }
        }
    }
}