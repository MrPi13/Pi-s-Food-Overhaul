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
    public class NaturalsScript
    {
        public void AddNaturals()
        {
            ItemRegistry.Register("roseskin", new ItemInfo
            {
                fullName = "Rose Skin",
                description = "The dark outer layer of a Roselight. The foliage is quite resistent, and it still has a slight glow to it.",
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
                    body.Eat(4f, -0.2f);
                    body.happiness -= 5f;
                    item.condition = 0f;
                    body.averagePain -= 5f;
                    body.sicknessAmount += 10f;
                    body.talker.EatBad();
                    Sound.Play("eatCrunch", body.transform.position);
                },
                useLimbAction = (limb, item) =>
                {
                    limb.pain = Mathf.Clamp(limb.pain + -40f, 0f, 100f);
                    limb.GetComponent<Painkillers>().opiateAmount += 16f;
                    item.condition -= 0.25f;   
                },
                qualities = new List<CraftingQuality>
                {
                    CUCoreUtils.CreateCraftingQuality("foliage", 1f),
                }

            }, AssetLoader.LoadEmbeddedSprite("Sprites.Rose_Skin.png"));
        }
    }
}
