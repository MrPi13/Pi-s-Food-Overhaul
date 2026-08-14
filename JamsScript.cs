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
    public class JamsScript
    {
        public void AddJams()
        {
            ItemRegistry.Register("geojam", new ItemInfo
            {
                fullName = "Geo Jam",
                description = "A blue-hued jam made from geofruit. Basic, accessible, but not very filling.",
                category = "custom",
                
                usable = true,
                usableOnLimb = false,
                decayMinutes = 20f,
                destroyAtZeroCondition = true,
                weight = 0.2f,
                scaleWeightWithCondition = true,
                value = 5,
                tags = "cangetwet,jam",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(6f, 0.1f);
                    body.Drink(+6f);
                    body.happiness += 2f;
                    body.talker.EatGood();
                    item.condition -= 0.5f;
                    Sound.Play("eatFlesh", body.transform.position);
                },

            }, AssetLoader.LoadEmbeddedSprite("Sprites.Geo_Jam.png"));

            ItemRegistry.Register("stonefruitjam", new ItemInfo
            {
                fullName = "Stonefruit Jam",
                description = "A neutral-tasting, coarse spread with a green hue. Made with opened stonefruits. Due to it being a dry fruit, it'll need some water to soften up into jam.",
                category = "custom",
                
                usable = true,
                usableOnLimb = false,
                decayMinutes = 40f,
                destroyAtZeroCondition = true,
                weight = 0.3f,
                scaleWeightWithCondition = true,
                value = 5,
                tags = "cangetwet,jam",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(8f, 0.1f);
                    body.happiness += 0.5f;
                    item.condition -= 0.5f;
                    Sound.Play("eatCrunch", body.transform.position);
                },

            }, AssetLoader.LoadEmbeddedSprite("Sprites.Stonefruit_Jam.png"));

            ItemRegistry.Register("cactusjam", new ItemInfo
            {
                fullName = "Cactus Jam",
                description = "A sweet jam made from cactus flesh, with all of its prickly spines removed. Watery, but yummy!",
                category = "custom",
                
                usable = true,
                usableOnLimb = false,
                decayMinutes = 20f,
                destroyAtZeroCondition = true,
                weight = 0.2f,
                scaleWeightWithCondition = true,
                value = 5,
                tags = "cangetwet,jam",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(4f, 0.05f);
                    body.Drink(+8f);
                    body.happiness += 1f;
                    item.condition -= 0.5f;
                    Sound.Play("drink", body.transform.position);
                },

            }, AssetLoader.LoadEmbeddedSprite("Sprites.Cactus_Jam.png"));

            ItemRegistry.Register("poppingjam", new ItemInfo
            {
                fullName = "Popping Jam",
                description = "A bright green jam that passively crackles. It emits a soft glow once disturbed... Its radiation reducing or boosting effects are enhanced. Still tasty, though!",
                category = "custom",
                
                usable = true,
                usableOnLimb = false,
                decayMinutes = 30f,
                destroyAtZeroCondition = true,
                weight = 0.2f,
                scaleWeightWithCondition = true,
                value = 6,
                tags = "cangetwet,jam",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(5f, 0.1f);
                    body.Drink(+5f);
                    body.happiness += 2f;
                    body.radiationSickness += UnityEngine.Random.Range(-20,10);
                    item.condition -= 0.5f;
                    Sound.Play("eatFlesh", body.transform.position);
                },

            }, AssetLoader.LoadEmbeddedSprite("Sprites.Popping_Jam.png"));

            ItemRegistry.Register("bananamash", new ItemInfo
            {
                fullName = "Banana Mash",
                description = "Bananas mashed together into what roughly resembles a watery jam. It tastes really nice now without the peel, but is slightly more radioactive.",
                category = "custom",
                
                usable = true,
                usableOnLimb = false,
                decayMinutes = 30f,
                destroyAtZeroCondition = true,
                weight = 0.2f,
                scaleWeightWithCondition = true,
                value = 10,
                tags = "cangetwet,jam",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(8f, 0.2f);
                    body.happiness += 1.5f;
                    body.radiationSickness += 3f;
                    item.condition -= 0.5f;
                    Sound.Play("eatFlesh", body.transform.position);
                },

            }, AssetLoader.LoadEmbeddedSprite("Sprites.Banana_Mash.png"));

            ItemRegistry.Register("numbingjam", new ItemInfo
            {
                fullName = "Numbing Jam",
                description = "A creamy, airy jam made from numberries. While it tastes disgusting, it can be applied directly to the skin to soothe aches. Lesser effect when eaten.",
                category = "custom",
                
                usable = true,
                usableOnLimb = true,
                decayMinutes = 60f,
                destroyAtZeroCondition = true,
                weight = 0.1f,
                scaleWeightWithCondition = true,
                value = 10,
                tags = "cangetwet,jam",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(3f, -0.2f);
                    body.happiness -= 2f;
                    item.condition -= 0.5f;
                    body.GetComponent<Painkillers>().opiateAmount += 8f;
                    body.talker.EatBad();
                    Sound.Play("eatFlesh", body.transform.position);
                },
                useLimbAction = (limb, item) =>
                {
                    limb.pain = Mathf.Clamp(limb.pain + -40f, 0f, 100f);
                    limb.GetComponent<Painkillers>().opiateAmount += 16f;
                    item.condition -= 0.25f;   
                }

            }, AssetLoader.LoadEmbeddedSprite("Sprites.Numbing_Jam.png"));

            ItemRegistry.Register("suspiciousjam", new ItemInfo
            {
                fullName = "Suspicious Jam",
                description = "A sticky, brown jam made with miscellaneous mushrooms smashed together. You don't know what it does, but at least it's edible?",
                category = "custom",
                
                usable = true,
                usableOnLimb = false,
                decayMinutes = 30f,
                destroyAtZeroCondition = true,
                weight = 0.2f,
                scaleWeightWithCondition = true,
                value = 5,
                tags = "cangetwet,jam",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(UnityEngine.Random.Range(-1f,2f), UnityEngine.Random.Range(-0.1f,0.1f));
                    body.happiness -= UnityEngine.Random.Range(-2f,1f);
                    item.condition -= 0.5f;
                    float SuspiciousEffect = UnityEngine.Random.Range(1f,100f);
                    if (SuspiciousEffect >= 80f)
                    {
                        body.GetComponent<Painkillers>().opiateAmount += 20f;
                        body.opiateHappiness +=10f;
                        body.talker.EatBad();
                    } else if (SuspiciousEffect >=60f)
                    {
                        body.caffeinated += 50f;
                        body.talker.EatMediocre();
                    } else if (SuspiciousEffect >=40f)
                    {
                        float sicknessRandom = UnityEngine.Random.Range(0,50);
                        body.sicknessAmount = Mathf.Clamp(body.sicknessAmount + sicknessRandom, 0f, 100f);
                    }
                    Sound.Play("eatFlesh", body.transform.position);
                },

            }, AssetLoader.LoadEmbeddedSprite("Sprites.Suspicious_Jam.png"));
        }
    }
}
