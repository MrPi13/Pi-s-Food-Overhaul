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
                    WornSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Ingredient_Pouch.png"),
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
                AssetLoader.LoadEmbeddedSprite("Sprites.Ingredient_Pouch.png"));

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
                    capacity = 15f,
                    Container = new ContainerProperties
                    {
                        Capacity = 4f,
                        MaxWeightPerItem = 1f,
                        EncumbranceReduction = 0.10f,
                        TagRestriction = new string[] { "jam" }
                    },
                    SpawnFrequency = 1
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.Jam_Jar.png"));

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
                    category = "food",
                    weight = 0.1f,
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
                AssetLoader.LoadEmbeddedSprite("Sprites.Yogurt_Cup.png"));

                ItemRegistry.Register("yogurtbottle", new CustomItemInfo  
                {
                    fullName = "Yogurt Bottle",
                    description = "A big plastic bottle with a cutesy pink hue. Contains unflavoured yogurt.",
                    destroyAtZeroCondition = false,
                    category = "food",
                    weight = 0.2f,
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
                AssetLoader.LoadEmbeddedSprite("Sprites.Yogurt_Bottle.png"));

                ItemRegistry.Register("icecreamtub", new CustomItemInfo  
                {
                    fullName = "Ice-cream Tub",
                    description = "A family-sized tub with a faded label, containing a huge portion of Ice-cream. Better be careful with brainfreeze!",
                    destroyAtZeroCondition = false,
                    category = "food",
                    weight = 0.15f,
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
                AssetLoader.LoadEmbeddedSprite("Sprites.Ice_Cream_Tub.png"));

                ItemRegistry.Register("oliveoilbottle", new CustomItemInfo  
                {
                    fullName = "Olive Oil Bottle",
                    description = "A tall bottle filled with extra virgin olive oil. You find the shape of the glass kinda funny.",
                    destroyAtZeroCondition = false,
                    category = "food",
                    weight = 0.15f,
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
                AssetLoader.LoadEmbeddedSprite("Sprites.Olive_Oil_Bottle.png"));

                /*ItemRegistry.Register("mortarandpestle", new CustomItemInfo  
                {
                    fullName = "Mortar And Pestle",
                    description = " A simple stick inside a wooden bowl, used for crushing food products into smaller food ",
                    destroyAtZeroCondition = false,
                    category = "custom",
                    weight = 0.2f,
                    value = 5,
                    tags = "cangetwet",
                    rec = new Recognition(4),
                    wearable = false,
                    SpawnFrequency = 1,
                    qualities = new List<CraftingQuality>
                    {
                        CUCoreUtils.CreateCraftingQuality("crushing", 100f)
                    }
                },
                AssetLoader.LoadEmbeddedSprite("Sprites.MortarPestle.png"));*/
        }
    }
}
