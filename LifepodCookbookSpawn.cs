using HarmonyLib;
using UnityEngine;

namespace ModNamespace
{
    public static class LifepodCookbookSpawn
    {
        // Set to false if the pod you start the run in should keep its vanilla blueprint
        public const bool IncludeStartingPod = true;

        // True only while a "Lifepod" prefab's contents are being spawned
        internal static bool spawningLifepod;
        // True only while the randomly placed world lifepods are being generated
        internal static bool generatingRandomPods;
    }

    // Marks when world generation is placing the random lifepods (not the starting one)
    [HarmonyPatch(typeof(WorldGeneration), "GenerateLifePods")]
    public static class GenerateLifePodsFlagPatch
    {
        static void Prefix() => LifepodCookbookSpawn.generatingRandomPods = true;
        static void Finalizer() => LifepodCookbookSpawn.generatingRandomPods = false;
    }

    // Marks when the contents of a Lifepod prefab are being instantiated
    [HarmonyPatch(typeof(WorldGeneration), nameof(WorldGeneration.GenerateEntityAtPos))]
    public static class LifepodEntitySpawnPatch
    {
        static void Prefix(GameObject basObj)
        {
            LifepodCookbookSpawn.spawningLifepod = basObj != null && basObj.name == "Lifepod";
        }

        // Finalizer runs even if the original throws, so the flag can never get stuck on
        static void Finalizer() => LifepodCookbookSpawn.spawningLifepod = false;
    }

    // Runs while the lifepod's blueprint is being instantiated
    [HarmonyPatch(typeof(BlueprintScript), "Awake")]
    public static class LifepodBlueprintRollPatch
    {
        static void Postfix(BlueprintScript __instance)
        {
            if (!LifepodCookbookSpawn.spawningLifepod)
                return;
            if (!LifepodCookbookSpawn.IncludeStartingPod && !LifepodCookbookSpawn.generatingRandomPods)
                return;
            if (!__instance.TryGetComponent(out Item item) || item.id != "blueprint")
                return;

            Vector3 pos = __instance.transform.position;
            Quaternion rot = __instance.transform.rotation;
            float roll = UnityEngine.Random.value;

            if (roll < 0.25f)
            {
                // 25%: cookbook only, so the blueprint is replaced
                SpawnCookbook(pos, rot.eulerAngles.z);
                Object.Destroy(__instance.gameObject);
            }
            else if (roll < 0.75f)
            {
                // 50%: blueprint only (vanilla), nothing to do
            }
            else
            {
                // 25%: both, cookbook placed slightly to the side
                SpawnCookbook(pos + Vector3.right * 0.4f, rot.eulerAngles.z);
            }
        }

        static void SpawnCookbook(Vector3 pos, float rotZ)
        {
            GameObject go = Utils.Create(BlueprintPoolPatch.CookbookId, pos, rotZ);
            if (go == null)
                Debug.LogWarning("[Cookbook] Utils.Create could not find 'cookbook'. Spawn it through CUCoreLib instead.");
        }
    }
}