using HarmonyLib;
using UnityEngine;
using System.Linq;

[HarmonyPatch(typeof(WorldGeneration), nameof(WorldGeneration.DistributeEntities))]
public static class BananaPlantPatch
{
    static void Prefix(GameObject basObj)
    {
        if (basObj == null || basObj.name != "bananaplant")
            return;

        BuildingEntity entity = basObj.GetComponent<BuildingEntity>();
        if (entity == null)
        {
            Debug.LogWarning("[BananaMod] bananaplant has no BuildingEntity component");
            return;
        }

        ItemDrop[] drops = entity.itemsDropOnDestroy ?? new ItemDrop[0];
        if (drops.Any(d => d.id == "banana"))
            return;

        entity.itemsDropOnDestroy = drops.AddToArray(new ItemDrop
        {
            id = "banana",
            chance = 1f,
            conditionMin = 0.8f,
            conditionMax = 1f
        });
    }
}