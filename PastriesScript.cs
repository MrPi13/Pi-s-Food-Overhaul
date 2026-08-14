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
using CUCoreLib.Patches;
//using Newtonsoft.Json.Linq;

namespace ModNamespace
{
    public class PastriesScript
    {
        public static Sprite toastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast.png");
        public static Sprite geoJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Geo_Jam.png");
        public static Sprite numbingJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Numbing_Jam.png");
        public static Sprite stonefruitJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Stonefruit_Jam.png");
        public static Sprite cactusJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Cactus_Jam.png");
        public static Sprite bananaMashToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Banana_Mash.png");
        public static Sprite poppingJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Popping_Jam.png");
        public static Sprite suspiciousJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Suspicious_Jam.png");
        //===========================================================================================
        public static Sprite BittentoastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.ToastBite.png");
        public static Sprite BittengeoJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Geo_JamBite.png");
        public static Sprite BittennumbingJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Numbing_JamBite.png");
        public static Sprite BittenstonefruitJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Stonefruit_JamBite.png");
        public static Sprite BittencactusJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Cactus_JamBite.png");
        public static Sprite BittenbananaMashToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Banana_MashBite.png");
        public static Sprite BittenpoppingJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Popping_JamBite.png");
        public static Sprite BittensuspiciousJamToastSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Toast_Suspicious_JamBite.png");

        public void AddPastries()
        {
            ItemRegistry.Register("toast", new CustomItemInfo
            {
                fullName = "Toast",
                description = "Bread, sliced and toasted. A little dry, and not too nutritious. Would go well with some jam or butter!",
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
                    body.Eat(4f, 0.2f);
                    body.Drink(-2f);
                    body.happiness += 1f;
                    item.condition -= 0.5f;
                    Sound.Play("eatCrunch", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittentoastSprite;
                    AuxiliaryScript.SetBiteIcon(item, BittentoastSprite);
                },
            }, toastSprite);

            ItemRegistry.Register("geojamtoast", new ItemInfo
            {
                fullName = "Geo Jam Toast",
                description = "Some toast with jam spread onto it. Could be a staple in a picnic, if it weren't for your situation. This one feels classic by this point.",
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
                    body.Drink(+6f);
                    body.happiness += 4f;
                    item.condition -= 0.5f;
                    Sound.Play("eatCrunch", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittengeoJamToastSprite;
                    AuxiliaryScript.SetBiteIcon(item, BittengeoJamToastSprite);
                },
            }, geoJamToastSprite);
            
            ItemRegistry.Register("stonefruitjamtoast", new ItemInfo
            {
                fullName = "Stonefruit Jam Toast",
                description = "Some toast with jam spread onto it. Could be a staple in a picnic, if it weren't for your situation. This one makes your throat dry.",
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
                    body.Drink(-3f);
                    body.happiness += 4f;
                    item.condition -= 0.5f;
                    Sound.Play("eatCrunch", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittenstonefruitJamToastSprite;
                    AuxiliaryScript.SetBiteIcon(item, BittenstonefruitJamToastSprite);
                },
            }, stonefruitJamToastSprite);

            ItemRegistry.Register("cactusjamtoast", new ItemInfo
            {
                fullName = "Cactus Jam Toast",
                description = "Some toast with jam spread onto it. Could be a staple in a picnic, if it weren't for your situation. This one is specially watery!",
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
                    body.Eat(10f, 0.2f);
                    body.Drink(10f);
                    body.happiness += 4f;
                    item.condition -= 0.5f;
                    Sound.Play("eatCrunch", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittencactusJamToastSprite;
                    AuxiliaryScript.SetBiteIcon(item, BittencactusJamToastSprite);
                },

            }, cactusJamToastSprite);

            ItemRegistry.Register("poppingjamtoast", new ItemInfo
            {
                fullName = "Popping Jam Toast",
                description = "Some toast with jam spread onto it. Could be a staple in a picnic, if it weren't for your situation. This one crackles with every bite!",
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
                    body.Eat(9f, 0.2f);
                    body.Drink(+2f);
                    body.happiness += -2f;
                    body.talker.EatMediocre();
                    body.GetComponent<Painkillers>().opiateAmount += 8f;
                    item.condition -= 0.5f;
                    body.radiationSickness += UnityEngine.Random.Range(-20,10);
                    Sound.Play("eatCrunch", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittenpoppingJamToastSprite;
                    AuxiliaryScript.SetBiteIcon(item, BittenpoppingJamToastSprite);
                },

            }, poppingJamToastSprite);

            ItemRegistry.Register("bananamashtoast", new ItemInfo
            {
                fullName = "Banana Mash Toast",
                description = "Some toast with jam spread onto it. Could be a staple in a picnic, if it weren't for your situation. This one could go well with some spice.",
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
                    body.Eat(14f, 0.2f);
                    body.Drink(+1f);
                    body.happiness += 4f;
                    item.condition -= 0.5f;
                    body.radiationSickness += UnityEngine.Random.Range(2,8);
                    Sound.Play("eatCrunch", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittenbananaMashToastSprite;
                    AuxiliaryScript.SetBiteIcon(item, BittenbananaMashToastSprite);
                },
            }, bananaMashToastSprite);

            ItemRegistry.Register("numbingjamtoast", new ItemInfo
            {
                fullName = "Numbing Jam Toast",
                description = "Some toast with jam spread onto it. Could be a staple in a picnic, if it weren't for your situation. This one makes your tongue tingle.",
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
                    body.Eat(11f, 0.2f);
                    body.Drink(+5f);
                    body.happiness += 4f;
                    item.condition -= 0.5f;
                    body.GetComponent<Painkillers>().opiateAmount += 7f;
                    Sound.Play("eatCrunch", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittennumbingJamToastSprite;
                    AuxiliaryScript.SetBiteIcon(item, BittennumbingJamToastSprite);
                },

            }, numbingJamToastSprite);

            ItemRegistry.Register("suspiciousjamtoast", new ItemInfo
            {
                fullName = "Suspicious Jam Toast",
                description = "Some toast with jam spread onto it. Could be a staple in a picnic, if it weren't for your situation. This one tastes funny!",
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
                    body.Eat(UnityEngine.Random.Range(8f,15f), UnityEngine.Random.Range(-0.1f,0.1f));
                    body.Drink(UnityEngine.Random.Range(-2f,4f));
                    body.happiness -= UnityEngine.Random.Range(-1f,5f);
                    item.condition -= 0.5f;
                    float SuspiciousEffect = UnityEngine.Random.Range(1f,100f);
                    if (SuspiciousEffect >= 80f)
                    {
                        body.GetComponent<Painkillers>().opiateAmount += 20f;
                        body.opiateHappiness +=20f;
                        body.talker.EatBad();
                    } else if (SuspiciousEffect >=60f)
                    {
                        body.caffeinated += 60f;
                        body.talker.EatMediocre();
                    } else if (SuspiciousEffect >=40f)
                    {
                        float sicknessRandom = UnityEngine.Random.Range(0,30);
                        body.sicknessAmount = Mathf.Clamp(body.sicknessAmount + sicknessRandom, 0f, 100f);
                        body.talker.EatGood();
                    }
                    Sound.Play("eatFlesh", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittensuspiciousJamToastSprite;
                    AuxiliaryScript.SetBiteIcon(item, BittensuspiciousJamToastSprite);
                },
            }, suspiciousJamToastSprite);
        }
    }
}
