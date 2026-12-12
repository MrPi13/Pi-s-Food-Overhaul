using System.Linq;
using HarmonyLib;

namespace ModNamespace
{
    [HarmonyPatch(typeof(Recipes), nameof(Recipes.SetUpRecipes))]
    public static class RecipeAlteringPatch
    {
        static void Postfix()
        {
            foreach (Recipe recipe in Recipes.recipes.Where(r => r?.result?.id == "pancake"))
            {
                int idx = recipe.items.FindIndex(i => i.specificId == "sap");
                if (idx < 0)
                    continue;
                recipe.items[idx] = new RecipeItem(0f)
                {
                    quality = new CraftingQuality("syrup", 100f),
                    isLiquid = true
                };
            }
        }
    }
}