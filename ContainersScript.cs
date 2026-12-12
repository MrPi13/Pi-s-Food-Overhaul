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
    public class ContainersScript
    {
        public void AddContainers()
        {
            ItemRegistry.Register("ingredientpouch", new CustomItemInfo
                {
                    fullName = "Ingredient Pouch",
                    description = "A Cloth bag with spice vials tied to it, specially crafted to hold ingredients for cooking. Has a strap for carrying over your shoulder.",
                    category = "custom",
                    weight = 0.75f,
                    value = 15,
                    tags = "cangetwet,ingredient,container",
                    rec = new Recognition(6),
                    wearable = true,
                    desiredWearLimb = "UpTorso",
                    WornSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Ingredient Pouch.png"),
                    WornSpriteOffset = new Vector2(-0.1f,-0.5f),
                    wearableVisualOffset = 1,
                    wearSlotId = "shoulder",
                    Container = new ContainerProperties
                    {
                        Capacity = 6f,
                        MaxWeightPerItem = 1f,
                        EncumbranceReduction = 0.20f,
                        TagRestriction = new string[] { "ingredient" }
                    },
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Ingredient Pouch.png"));

                ItemRegistry.Register("jamjar", new CustomItemInfo  
                {
                    fullName = "Jam Jar",
                    description = "A transparent jar made for holding various jams. Your captors spoke about bringing these to picnics.",
                    destroyAtZeroCondition = false,
                    category = "container",
                    weight = 0.2f,
                    value = 8,
                    tags = "cangetwet,container",
                    rec = new Recognition(6),
                    wearable = false,
                    Container = new ContainerProperties
                    {
                        Capacity = 4f,
                        MaxWeightPerItem = 1f,
                        EncumbranceReduction = 0.10f,
                        TagRestriction = new string[] { "jam" }
                    },
                    SpawnFrequency = 1
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Jam Jar.png"));

                ItemRegistry.Register("spoon", new CustomItemInfo  
                {
                    fullName = "Metal Spoon",
                    description = "A metallic spoon made for taking smaller portions out of food, and sometimes medicine. This one holds 15 Ml of liquid.",
                    destroyAtZeroCondition = false,
                    category = "custom",
                    weight = 0.2f,
                    value = 5,
                    tags = "cangetwet,container",
                    rec = new Recognition(6),
                    wearable = false,
                    capacity = 15f,
                    defaultContents = new List<LiquidStack>
                    {
                        new LiquidStack("groundwater", 0f) 
                    },
                    useAction = (body, item) =>
                    {
                        item.GetComponent<WaterContainerItem>().Drink(body);
                    },
                    SpawnFrequency = 1
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Spoon.png"));

                ItemRegistry.Register("yogurtcup", new CustomItemInfo  
                {
                    fullName = "Yogurt Cup",
                    description = "A small cup containing yogurt. Eating from it is a little messy.",
                    destroyAtZeroCondition = false,
                    scaleWeightWithCondition = true,
                    category = "food",
                    weight = 0.3f,
                    value = 2,
                    tags = "cangetwet,container",
                    rec = new Recognition(6),
                    wearable = false,
                    capacity = 125f,
                    defaultContents = new List<LiquidStack>
                    {
                        new LiquidStack("yogurt", 125f) 
                    },
                    useAction = (body, item) =>
                    {
                        item.GetComponent<WaterContainerItem>().Drink(body);
                    },
                    SpawnFrequency = 1
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Yogurt Cup.png"));

                ItemRegistry.Register("yogurtbottle", new CustomItemInfo  
                {
                    fullName = "Yogurt Bottle",
                    description = "A big plastic bottle with a cutesy pink hue. Contains unflavoured yogurt.",
                    destroyAtZeroCondition = false,
                    scaleWeightWithCondition = true,
                    category = "food",
                    weight = 1.8f,
                    value = 4,
                    tags = "cangetwet,container",
                    rec = new Recognition(6),
                    wearable = false,
                    capacity = 1000f,
                    defaultContents = new List<LiquidStack>
                    {
                        new LiquidStack("yogurt", 1000f) 
                    },
                    useAction = (body, item) =>
                    {
                        item.GetComponent<WaterContainerItem>().Drink(body);
                    },
                    SpawnFrequency = 1
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Yogurt Bottle.png"));

                ItemRegistry.Register("icecreamtub", new CustomItemInfo  
                {
                    fullName = "Ice-cream Tub",
                    description = "A family-sized tub with a faded label, containing a huge portion of Ice-cream. Better be careful with brainfreeze!",
                    destroyAtZeroCondition = false,
                    scaleWeightWithCondition = true,
                    category = "food",
                    weight = 2.0f,
                    value = 4,
                    tags = "cangetwet,container",
                    rec = new Recognition(6),
                    wearable = false,
                    capacity = 1500f,
                    defaultContents = new List<LiquidStack>
                    {
                        new LiquidStack("icecream", 1500f) 
                    },
                    useAction = (body, item) =>
                    {
                        item.GetComponent<WaterContainerItem>().Drink(body);
                    },
                    SpawnFrequency = 1
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Ice Cream Tub.png"));

                ItemRegistry.Register("oliveoilbottle", new CustomItemInfo  
                {
                    fullName = "Olive Oil Bottle",
                    description = "A tall bottle filled with extra virgin olive oil. You find the shape of the glass kinda funny.",
                    destroyAtZeroCondition = false,
                    scaleWeightWithCondition = true,
                    category = "food",
                    weight = 1.3f,
                    value = 4,
                    tags = "cangetwet,container",
                    rec = new Recognition(6),
                    wearable = false,
                    capacity = 750f,
                    defaultContents = new List<LiquidStack>
                    {
                        new LiquidStack("oliveoil", 750f) 
                    },
                    useAction = (body, item) =>
                    {
                        item.GetComponent<WaterContainerItem>().Drink(body);
                    },
                    SpawnFrequency = 1
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Olive Oil Bottle.png"));

                ItemRegistry.Register("orangejuicecarton", new CustomItemInfo  
                {
                    fullName = "Orange Juice Carton",
                    description = "A carton that can hold 0.8L of liquid. It smells disgusting to you.",
                    destroyAtZeroCondition = false,
                    scaleWeightWithCondition = true,
                    category = "food",
                    weight = 1.65f,
                    value = 4,
                    tags = "cangetwet,container",
                    rec = new Recognition(6),
                    wearable = false,
                    capacity = 800f,
                    defaultContents = new List<LiquidStack>
                    {
                        new LiquidStack("orangejuice", 800f) 
                    },
                    useAction = (body, item) =>
                    {
                        item.GetComponent<WaterContainerItem>().Drink(body);
                    },
                    SpawnFrequency = 1
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Orange Juice Carton.png"));

                ItemRegistry.Register("sportsdrinkbottle", new CustomItemInfo  
                {
                    fullName = "Sports Drink Bottle",
                    description = "A dark plastic bottle that can hold 0.5L of liquid. Full of electrolytes!",
                    destroyAtZeroCondition = false,
                    scaleWeightWithCondition = true,
                    category = "food",
                    weight = 1f,
                    value = 4,
                    tags = "cangetwet,container",
                    rec = new Recognition(6),
                    wearable = false,
                    capacity = 500f,
                    defaultContents = new List<LiquidStack>
                    {
                        new LiquidStack("sportsdrink", 500f) 
                    },
                    useAction = (body, item) =>
                    {
                        item.GetComponent<WaterContainerItem>().Drink(body);
                    },
                    SpawnFrequency = 1
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Sports Drink Bottle.png"));

                ItemRegistry.Register("hotsaucebottle", new CustomItemInfo  
                {
                    fullName = "Hot Sauce Bottle",
                    description = "A red bottle capable of storing 0.3L of liquid. Really spicy, just opening the lid makes your eyes water.",
                    destroyAtZeroCondition = false,
                    scaleWeightWithCondition = true,
                    category = "food",
                    weight = 0.8f,
                    value = 4,
                    tags = "cangetwet,container",
                    rec = new Recognition(6),
                    wearable = false,
                    capacity = 300f,
                    defaultContents = new List<LiquidStack>
                    {
                        new LiquidStack("hotsauce", 300f) 
                    },
                    useAction = (body, item) =>
                    {
                        item.GetComponent<WaterContainerItem>().Drink(body);
                    },
                    SpawnFrequency = 1
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Hot Sauce Bottle.png"));

                ItemRegistry.Register("cookbook", new CustomItemInfo
                {
                    fullName = "Cooking book",
                    description = "A colorful book with pictures and detailed hand-written instructions on how to make food. With this, you could learn to make decent food very easily!",
                    destroyAtZeroCondition = true,
                    scaleWeightWithCondition = false,
                    category = "food",
                    weight = 0.8f,
                    value = 4,
                    tags = "cangetwet",
                    rec = new Recognition(6),
                    wearable = false,
                    useAction = (body, item) =>
                    {
                        // Use the stored roll if there is a valid one, otherwise roll from the cookbook pool now
                        BlueprintScript bp = item.GetComponent<BlueprintScript>();
                        int idx = bp != null ? bp.recipeIndex : -1;

                        if (idx < 0 || idx >= Recipes.recipes.Count
                            || !BlueprintPoolPatch.IsCookbookRecipe(Recipes.recipes[idx]))
                        {
                            idx = BlueprintPoolPatch.RandomIndex(BlueprintPoolPatch.IsCookbookRecipe);
                            if (idx < 0)
                            {
                                UnityEngine.Debug.LogWarning("[Cookbook] No cookbook recipes found, nothing to learn.");
                                return;
                            }
                        }

                        item.condition = 0f;
                        body.skills.AddExp(2, 25f);

                        Recipe recipe = Recipes.recipes[idx];
                        recipe.INT = 0;

                        string text = Locale.GetOther("learnedrecipe");
                        text = text.Replace("r1", Locale.GetItem(recipe.simpleName));
                        PlayerCamera.main.DoAlert(text, false);

                        PlayerCamera.main.selectedRecipe = idx;
                        if (!PlayerCamera.main.craftingPanel.activeSelf)
                            PlayerCamera.main.OpenCraftScreen();
                        else
                            PlayerCamera.main.RefreshRecipeList();

                        Sound.Play("combine", item.transform.position, false, true, null, 1f, 1f, false, false);
                    },
                    SpawnFrequency = 1
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Cook Book.png"));

                ItemRegistry.Register("immersionheater", new CustomItemInfo
                {
                    fullName = "Immersion Heater",
                    description = "A small hand-held heating element, powered by a small battery. Pretty efficient, and could be used for cooking!",
                    destroyAtZeroCondition = false,
                    category = "utility",
                    weight = 0.2f,
                    value = 4,
                    tags = "cangetwet,container",
                    rec = new Recognition(9),
                    decayMinutes = 0f,
                    wearable = false,
                    Battery = new BatteryProperties
                    {
                        StartCharge = 1f,
                        Preset = BatteryItem.BatteryPreset.Small
                    },
                    qualities = new List<CraftingQuality> { CUCoreUtils.CreateCraftingQuality("heatsource", 20f, null) },
                    SpawnFrequency = 1
                }.AddSpawnComponent<ContainersScript.ImmersionHeaterScript>(), AssetLoader.LoadEmbeddedSprite("Sprites.Immersion Heater.png", 8f, null));
        }
        public sealed class ImmersionHeaterScript : MonoBehaviour
        {
            private void Awake()
            {
                this.item = base.GetComponent<Item>();
            }
            private void Update()
            {
                bool flag = this.item == null || this.item.battery == null;
                if (!flag)
                {
                    bool flag2 = this.item.battery.GetCharge() <= 0f;
                    if (flag2)
                    {
                        CraftingQuality craftingQuality = this.item.Stats.qualities.FirstOrDefault<CraftingQuality>((CraftingQuality q) => q.id == "heatsource");
                        bool flag3 = craftingQuality != null;
                        if (flag3)
                        {
                            craftingQuality.amount = 0f;
                        }
                    }
                    else
                    {
                        CraftingQuality craftingQuality2 = this.item.Stats.qualities.FirstOrDefault<CraftingQuality>((CraftingQuality q) => q.id == "heatsource");
                        bool flag4 = craftingQuality2 != null;
                        if (flag4)
                        {
                            craftingQuality2.amount = 20f;
                        }
                    }
                }
            }

            private Item item;
        }
    }
    
}
