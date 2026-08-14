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
using UnityEngine.Rendering.Universal;
//using Newtonsoft.Json.Linq;

namespace ModNamespace
{
    public class DrinksScript
    {
        public void AddDrinks()
        {
            LiquidRegistry.Register("latte", new CustomLiquidInfo
            {
                name = "Latte",
                description = "Sweet beverage made from coffee, warm milk, and a little bit of sugar. Not as stimulating as pure coffee, but definitely sweeter and less toxic.",
                color = new Color(0.95f, 0.77f, 0.4f),
                valuePerLiter = 20f,
                healthUsable = false,
                injectable = true,
                injectionSickness = 0.4f,
                onDrink = (ml, body) =>
                {
                    float liters = ml * 0.01f;
                    body.Drink(liters * 9f);
                    body.weightOffset += liters;
                    body.temperature += liters * 0.5f;
                    body.happiness += 2f * liters;
                    body.caffeinated += 50f;
                    body.talker.EatGood();
                },
                onHealthUse = (ml, limb) =>
                {
                    float dose = ml * 0.01f;
                    limb.body.happiness -= dose * 8f;
                    limb.body.bloodVolume += dose * 0.5f;
                    limb.body.sicknessAmount += dose * 7f;
                    limb.body.bloodViscosity += dose * 10f;
                },

                qualities = new List<CraftingQuality>
                {
                    CUCoreUtils.CreateCraftingQuality("water", 0.5f)
                }
            });

            LiquidRegistry.Register("meatsauce", new CustomLiquidInfo
            {
                name = "Meat Sauce",
                description = "A deep red condiment made by crushing, rendering, and filtering blobflesh. It doesn't taste good on its own, but can be used as a condiment for various dishes.",
                color = new Color(0.59f, 0.13f, 0.13f),
                valuePerLiter = 16f,
                healthUsable = false,
                injectable = true,
                injectionSickness = 0.4f,
                onDrink = (ml, body) =>
                {
                    float liters = ml * 0.01f;
                    body.Drink(liters * 4f);
                    body.Eat(liters * 4f,liters*1f);
                    body.weightOffset += liters;
                    body.happiness -= 1f * liters;
                    body.talker.EatMediocre();
                },
                onHealthUse = (ml, limb) =>
                {
                    float dose = ml * 0.01f;
                    limb.body.happiness -= dose * 12f;
                    limb.pain += dose * 10f;
                    limb.body.sicknessAmount += dose * 15f;
                    limb.body.bloodViscosity += dose * 50f;
                },

                qualities = new List<CraftingQuality>
                {
                    CUCoreUtils.CreateCraftingQuality("condiments", 1f),
                    CUCoreUtils.CreateCraftingQuality("fat", 0.25f)
                }
            });
            LiquidRegistry.Register("hellucetea", new CustomLiquidInfo
            {
                name = "Helluce Tea",
                description = "A Spicy medicinal tea made with helluce. All of its healing capabilities seem to be boosted. Its heating hability has severely dampened, as they have been used up to heat the tea's water.",
                color = new Color(0.58f, 0.28f, 0.69f),
                valuePerLiter = 25f,
                healthUsable = false,
                injectable = true,
                injectionSickness = 0.4f,
                onDrink = (ml, body) =>
                {
                    float liters = ml * 0.01f;
                    body.internalBleeding -= (liters*(body.internalBleeding*0.7f));
                    body.hearingLoss -= (liters*(body.hearingLoss*0.7f));
                    body.Drink(liters * 10f);
                    body.weightOffset += liters;
                    body.temperature += 1f;
                },
                onHealthUse = (ml, limb) =>
                {
                    float dose = ml * 0.01f;
                    limb.body.happiness -= dose * 10f;
                    limb.pain -= dose * 10f;
                    limb.body.temperature += dose * 2f;
                    limb.body.sicknessAmount += dose * 20f;
                    limb.body.internalBleeding -= (dose*(limb.body.internalBleeding*0.5f));
                    limb.body.hearingLoss -= (dose*(limb.body.hearingLoss*0.5f));
                    limb.body.bloodViscosity += dose * 10f;
                },
            });
            LiquidRegistry.Register("poptea", new CustomLiquidInfo
            {
                name = "Pop Tea",
                description = "A slightly gooey, disgusting-looking tea made with popskin. Drinking it gives you a pang of adrenaline, and on top of that, it's actually pretty analgesic! It does make you feel woozy, though. Can be soaked on a limb for pain relief.",
                color = new Color(0.58f, 0.28f, 0.69f),
                valuePerLiter = 25f,
                healthUsable = true,
                injectable = true,
                injectionSickness = 0.4f,
                onDrink = (ml, body) =>
                {
                    float liters = ml * 0.01f;
                    body.adrenaline += liters * 10f;
                    body.Drink(liters * 10f);
                    body.averagePain -= liters * 20f;
                    body.consciousness -= (liters * (body.consciousness * 50f));
                    body.weightOffset += liters;
                    body.happiness += liters * 2f;
                    body.talker.EatMediocre();
                },
                onHealthUse = (ml, limb) =>
                {
                    float dose = ml * 0.01f;
                    limb.body.adrenaline += dose * 25f;
                    limb.pain -= dose * 30f;
                    limb.body.consciousness -= (dose * (limb.body.consciousness * 60f));
                },
            });

            LiquidRegistry.Register("rosetea", new CustomLiquidInfo
            {
                name = "Rose Tea",
                description = "A pale pink tea made with the skin of a Rose Pod. It tastes horrible, and doesn't sit well on your stomach. When ingested, it reacts with stomach acid and makes you glow for a while. Somewhat antibiotic.",
                color = new Color(0.97f, 0.65f, 0.86f),
                valuePerLiter = 25f,
                healthUsable = true,
                injectable = true,
                injectionSickness = 0.4f,
                onDrink = (ml, body) =>
                {
                    float liters = ml * 0.01f;

                    body.Drink(liters * 10f);
                    body.weightOffset += liters;
                    body.happiness -= liters * 3f;
                    body.talker.EatBad();

                    GameObject lightObject = new GameObject("RoseTeaGlow");

                    lightObject.transform.SetParent(body.transform);
                    lightObject.transform.localPosition = Vector3.zero;

                    Light2D light = lightObject.AddComponent<Light2D>();

                    light.lightType = Light2D.LightType.Point;
                    light.color = new Color(0.97f, 0.65f, 0.86f);

                    light.intensity = 2f;
                    light.pointLightInnerRadius = 0f;
                    light.pointLightOuterRadius = 35f;
                    RoseTeaGlow.StartFade(light, 360f);
                },
                onHealthUse = (ml, limb) =>
                {
                    if (limb.infected)
                    {
                        PlayerCamera.main.showInfection[Array.IndexOf<Limb>(limb.body.limbs, limb)] = true;
                    }
                },
            });

            LiquidRegistry.Register("chocolatesauce", new CustomLiquidInfo
            {
                name = "Chocolate Sauce",
                description = "A condiment made with chocolate, used to be drizzled on top of pastries, ice-cream, and various other desserts. Yummy on its own, but your stomach won't like it.",
                color = new Color(0.66f, 0.28f, 0.2f),
                valuePerLiter = 25f,
                healthUsable = true,
                injectable = true,
                injectionSickness = 0.4f,
                onDrink = (ml, body) =>
                {
                    float liters = ml * 0.01f;
                    body.Eat(liters * 4f,liters*0.1f);
                    body.Drink(liters * 10f);
                    body.sicknessAmount += liters * 3f;
                    body.weightOffset += liters;
                    body.happiness -= liters * 3f;
                    body.talker.EatGood();
                },
            });
        }
    }
    public class RoseTeaGlow : MonoBehaviour
    {
        private Light2D light;
        private float duration;
        private float elapsed;

        public static void StartFade(Light2D light, float duration)
        {
            RoseTeaGlow glow = light.gameObject.AddComponent<RoseTeaGlow>();

            glow.light = light;
            glow.duration = duration;
            glow.elapsed = 0f;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;

            float progress = elapsed / duration;

            light.intensity = Mathf.Lerp(2f, 0f, progress);

            if (progress >= 1f)
            {
                Destroy(gameObject);
            }
        }
    }
}
