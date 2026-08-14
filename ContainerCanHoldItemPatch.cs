using System;
using HarmonyLib;
namespace ModNamespace
{
    [HarmonyPatch(typeof(Container), "CanHoldItem")]
    public static class ContainerCanHoldItemPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(Container __instance, Item item, ref bool __result)
        {
            // Preserve the game's weight restrictions
            if (item.totalWeight > __instance.maxWeightPerItem ||
                __instance.GetHoldingWeight() + item.totalWeight > __instance.maxWeight)
            {
                __result = false;
                return false;
            }

            // No tag restriction = allow the item
            if (__instance.tagRestriction == null ||
                __instance.tagRestriction.Length == 0)
            {
                __result = true;
                return false;
            }

            // Get the raw tags directly from ItemInfo
            string rawTags = item.Stats.tags;

            // Item has no tags = reject
            if (string.IsNullOrEmpty(rawTags))
            {
                __result = false;
                return false;
            }

            // Split "cangetwet,ingredient,container" into individual tags
            string[] itemTags = rawTags.Split(',');

            // Check every item tag against every allowed container tag
            foreach (string itemTag in itemTags)
            {
                foreach (string allowedTag in __instance.tagRestriction)
                {
                    if (string.Equals(
                        itemTag.Trim(),
                        allowedTag.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        __result = true;
                        return false;
                    }
                }
            }

            // No matching tag was found
            __result = false;
            return false;
        }
    }
}