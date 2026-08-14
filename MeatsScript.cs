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
    public class MeatsScript
    {
        public static Sprite sausageSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Sausage.png");
        public static Sprite bloodSausageSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Blood_Sausage.png");
        public static Sprite kebabSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Kebab.png");
        public static Sprite beefJerkySprite = AssetLoader.LoadEmbeddedSprite("Sprites.Beef_Jerky.png");
        //===========================================================================================
        public static Sprite BittensausageSprite = AssetLoader.LoadEmbeddedSprite("Sprites.SausageBite.png");
        public static Sprite BittenbloodSausageSprite = AssetLoader.LoadEmbeddedSprite("Sprites.Blood_SausageBite.png");
        public static Sprite BittenkebabSprite = AssetLoader.LoadEmbeddedSprite("Sprites.KebabBite1.png");
        public static Sprite BittenkebabSprite2 = AssetLoader.LoadEmbeddedSprite("Sprites.KebabBite2.png");
        public static Sprite BittenbeefJerkySprite = AssetLoader.LoadEmbeddedSprite("Sprites.Beef_JerkyBite.png");

        public void AddMeats()
        {
            ItemRegistry.Register("sausage", new ItemInfo
            {
                fullName = "Sausage",
                description = "A standard sausage made by stuffing intestines with meat. A bit bland, but still filling.",
                category = "food",
                
                usable = true,
                usableOnLimb = false,
                decayMinutes = 45f,
                destroyAtZeroCondition = true,
                weight = 0.35f,
                scaleWeightWithCondition = true,
                value = 7,
                tags = "cangetwet",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(8f, 0.1f);
                    body.happiness += 1f;
                    item.condition -= 0.2f;
                    Sound.Play("eatFlesh", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittensausageSprite;
                    AuxiliaryScript.SetBiteIcon(item, BittensausageSprite);
                },

            }, sausageSprite);

            ItemRegistry.Register("bloodsausage", new ItemInfo
            {
                fullName = "Blood Sausage",
                description = "A dark sausage made by filling empty intestines with meat and blood, cooked over oil. Sickening in excess, but really fatty and filling.",
                category = "food",
                
                usable = true,
                usableOnLimb = false,
                decayMinutes = 35f,
                destroyAtZeroCondition = true,
                weight = 0.35f,
                scaleWeightWithCondition = true,
                value = 4,
                tags = "cangetwet",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(8f, 0.1f);
                    body.happiness += 0.5f;
                    item.condition -= 0.25f;
                    body.sicknessAmount = Mathf.Clamp(body.sicknessAmount + 5f, 0f, 100f);
                    Sound.Play("eatFlesh", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittenbloodSausageSprite;
                    AuxiliaryScript.SetBiteIcon(item, BittenbloodSausageSprite);
                },

            }, bloodSausageSprite);

            ItemRegistry.Register("kebab", new ItemInfo
            {
                fullName = "Kebab",
                description = "Whatever meats you could find, pierced through a wooden stick and cooked. Lightweight, easy to carry around.",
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
                    body.Eat(6f, 0.1f);
                    body.happiness += 1f;
                    item.condition -= 0.34f;
                    Sound.Play("eatFlesh", body.transform.position);
                    if(item.condition >= 0.5f)
                    {
                        item.GetComponent<SpriteRenderer>().sprite = BittenkebabSprite;
                        AuxiliaryScript.SetBiteIcon(item, BittenkebabSprite);
                    } else if(item.condition > 0){
                        item.GetComponent<SpriteRenderer>().sprite = BittenkebabSprite2;
                        AuxiliaryScript.SetBiteIcon(item, BittenkebabSprite2);
                    } else{
                        body.PickUpItem(Utils.Create("stick", PlayerCamera.main.body.transform.position, 45f).GetComponent<Item>(),1,false);
                    }
                },

            }, kebabSprite);

            ItemRegistry.Register("beefjerky", new ItemInfo
            {
                fullName = "Beef Jerky",
                description = "Sliced cuts of dried meat, dehydrated over low heat and wrapped in a canvas. Not very flavorful, but effectively never spoils.",
                category = "custom",
                
                usable = true,
                usableOnLimb = false,
                decayMinutes = 5000f,
                destroyAtZeroCondition = true,
                weight = 0.3f,
                scaleWeightWithCondition = true,
                value = 4,
                tags = "cangetwet",
                rec = new Recognition(1),
                useAction = (body, item) =>
                {
                    body.Eat(10f, 0.1f);
                    body.Drink(-3f);
                    body.happiness += 1f;
                    item.condition -= 0.5f;
                    Sound.Play("eatFlesh", body.transform.position);
                    item.GetComponent<SpriteRenderer>().sprite = BittenbeefJerkySprite;
                    AuxiliaryScript.SetBiteIcon(item, BittenbeefJerkySprite);
                },

            }, beefJerkySprite);
        }
    }
}
