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
    public class SweetsScript
    {
        public static Sprite rawSugarSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Raw_Sugar.png");
        public static Sprite refinedSugarSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Refined_Sugar.png");
        public static Sprite donutSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Donut.png");
        public static Sprite bananaSplitSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Banana_Split.png");
        public static Sprite tanghuluSprite = AssetLoader.LoadEmbeddedSprite("Sprites.tanghulu.png");
        //===========================================================================================
        public static Sprite BittentanghuluSprite = AssetLoader.LoadEmbeddedSprite("Sprites.tanghuluBite1.png");
        public static Sprite BittentanghuluSprite2 = AssetLoader.LoadEmbeddedSprite("Sprites.tanghuluBite2.png");
        public static Sprite BittenbananaSplitSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Banana_SplitBite1.png");
        public static Sprite BittenbananaSplitSprite2 = AssetLoader.LoadEmbeddedSprite("Sprites.Banana_SplitBite2.png");
        public static Sprite BittendonutSprite = AssetLoader.LoadEmbeddedSprite("Sprites.DonutBite.png");

        public void AddSweets()
        {
            ItemRegistry.Register("rawsugar", new ItemInfo
            {
                fullName = "Raw Sugar",
                description = "Unrefined sugar made from the caramelization and crushing of sugary products. Sickening to eat on its own, but could be used for other recipes.",
                category = "custom",
                usable = true,
                usableOnLimb = false,
                decayMinutes = 20f,
                destroyAtZeroCondition = true,
                weight = 0.5f,
                scaleWeightWithCondition = true,
                value = 4,
                tags = "cangetwet",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(5f, 0.2f);
                    body.happiness += 2f;
                    body.sicknessAmount += 3f;
                    item.condition -= 0.5f;
                    Sound.Play("eatCrunch", body.transform.position);
                },
                qualities = new List<CraftingQuality>
                {
                    CUCoreUtils.CreateCraftingQuality("sweet", 4f),
                    CUCoreUtils.CreateCraftingQuality("sugar", 4f),
                }
            }, rawSugarSprite);

            ItemRegistry.Register("refinedsugar", new ItemInfo
            {
                fullName = "Refined Sugar",
                description = "Bright white, processed sugar. Somehow feels even sweeter than raw sugar. Much more efficient in recipes than its less processed counterpart.",
                category = "food",
                usable = true,
                usableOnLimb = false,
                decayMinutes = 20f,
                destroyAtZeroCondition = true,
                weight = 0.5f,
                scaleWeightWithCondition = true,
                value = 4,
                tags = "cangetwet",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(6f, 0.2f);
                    body.happiness += 3f;
                    body.sicknessAmount += 5f;
                    item.condition -= 0.5f;
                    Sound.Play("eatCrunch", body.transform.position);
                },
                qualities = new List<CraftingQuality>
                {
                    CUCoreUtils.CreateCraftingQuality("sweet", 3f),
                    CUCoreUtils.CreateCraftingQuality("sugar", 10f),
                }
            }, rawSugarSprite);

            ItemRegistry.Register("tanghulu", new ItemInfo
            {
                fullName = "Tanghulu",
                description = "Whatever fruits you could find, covered in caramel, pierced through a stick to prevent messes. A quick snack, but slightly fatty.",
                category = "custom",
                usable = true,
                usableOnLimb = false,
                decayMinutes = 30f,
                destroyAtZeroCondition = true,
                weight = 0.15f,
                scaleWeightWithCondition = true,
                value = 4,
                tags = "cangetwet",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(5f, 0.2f);
                    body.happiness += 3f;
                    item.condition -= 0.34f;
                    Sound.Play("eatCrunch", body.transform.position);
                    if(item.condition >= 0.5f)
                    {
                        item.GetComponent<SpriteRenderer>().sprite = BittentanghuluSprite;
                        AuxiliaryScript.SetBiteIcon(item, BittentanghuluSprite);
                    } else if(item.condition > 0){
                        item.GetComponent<SpriteRenderer>().sprite = BittentanghuluSprite2;
                        AuxiliaryScript.SetBiteIcon(item, BittentanghuluSprite2);
                    } else{
                        body.PickUpItem(Utils.Create("stick", PlayerCamera.main.body.transform.position, 45f).GetComponent<Item>(),1,false);
                    }
                },
            }, tanghuluSprite);
            ItemRegistry.Register("bananasplit", new ItemInfo
            {
                fullName = "Banana Split",
                description = "Three dollops of ice-cream served with two bananas and a chocolate sauce drizzled all over. You feel on the top of the world eating this, nevermind the radiation! Filling, fatty, and delicious.",
                category = "food",
                
                usable = true,
                usableOnLimb = false,
                decayMinutes = 60f,
                destroyAtZeroCondition = true,
                weight = 0.4f,
                scaleWeightWithCondition = true,
                value = 8,
                tags = "cangetwet",
                rec = new Recognition(2),
                useAction = (body, item) =>
                {
                    body.Eat(15f, 0.2f);
                    body.Drink(+6f);
                    body.happiness += 10f;
                    item.condition -= 0.34f;
                    Sound.Play("eatFlesh", body.transform.position);
                    body.sicknessAmount += 1f;
                    body.radiationSickness += UnityEngine.Random.Range(2,6);
                    if(item.condition >= 0.5f)
                    {
                        item.GetComponent<SpriteRenderer>().sprite = BittenbananaSplitSprite;
                        AuxiliaryScript.SetBiteIcon(item, BittenbananaSplitSprite);
                    } else if(item.condition > 0){
                        item.GetComponent<SpriteRenderer>().sprite = BittenbananaSplitSprite2;
                        AuxiliaryScript.SetBiteIcon(item, BittenbananaSplitSprite2);
                    }
                },
            }, bananaSplitSprite);

            ItemRegistry.Register("donut", new ItemInfo
            {
                fullName = "Donut",
                description = "A crispy pastry made from rolled up dough, with a chocolatey glaze on top. Fatty and sickening, but you feel satisfied eating it.",
                category = "food",
                
                usable = true,
                usableOnLimb = false,
                decayMinutes = 60f,
                destroyAtZeroCondition = true,
                weight = 0.4f,
                scaleWeightWithCondition = true,
                value = 8,
                tags = "cangetwet",
                rec = new Recognition(2),
                useAction = (body, item) =>
                {
                    body.Eat(12f, 0.2f);
                    body.Drink(-1f);
                    body.sicknessAmount += 5f;
                    body.happiness += 6f;
                    item.condition -= 0.5f;
                    Sound.Play("eatCrunch", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittendonutSprite;
                    AuxiliaryScript.SetBiteIcon(item, BittendonutSprite);
                },
            }, donutSprite);            
        }
    }
}
