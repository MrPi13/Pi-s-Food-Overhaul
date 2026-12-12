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
    public class RecipesScript
    {
        public void AddRecipes()
        {
            //=======================================
            //--------- RECEITAS DE GELÉIA ----------
            //=======================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 3,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "geojam",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.5f) { specific = true, specificId = "geofruit" },
                    new RecipeItem(0.5f) { specific = true, specificId = "geofruit" },
                    new RecipeItem(0f) { quality = new CraftingQuality("hammering", 1f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                },
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 3,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "stonefruitjam",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.5f) { specific = true, specificId = "stonefruitopen" },
                    new RecipeItem(0.5f) { specific = true, specificId = "stonefruitopen" },
                    new RecipeItem(0f) { quality = new CraftingQuality("hammering", 1f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                },
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 3,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "cactusjam",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.5f) { specific = true, specificId = "cactusflesh" },
                    new RecipeItem(0.5f) { specific = true, specificId = "cactusflesh" },
                    new RecipeItem(0f) { quality = new CraftingQuality("hammering", 1f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                },
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 3,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "poppingjam",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.5f) { specific = true, specificId = "popfruit" },
                    new RecipeItem(0.5f) { specific = true, specificId = "popfruit" },
                    new RecipeItem(0f) { quality = new CraftingQuality("hammering", 1f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                },
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 3,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "bananamash",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.5f) { specific = true, specificId = "banana" },
                    new RecipeItem(0.5f) { specific = true, specificId = "banana" },
                    new RecipeItem(0f) { quality = new CraftingQuality("hammering", 1f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                },
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 3,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "numbingjam",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.5f) { specific = true, specificId = "mushpear" },
                    new RecipeItem(0.5f) { specific = true, specificId = "mushpear" },
                    new RecipeItem(0f) { quality = new CraftingQuality("hammering", 1f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                },
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 3,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "suspiciousjam",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.5f) { specific = true, specificId = "browncap" },
                    new RecipeItem(0.5f) { specific = true, specificId = "browncap" },
                    new RecipeItem(0f) { quality = new CraftingQuality("hammering", 1f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                },
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 9,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "steak",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { quality = new CraftingQuality("meat", 1f)},
                    new RecipeItem(50f) { quality = CUCoreUtils.CreateCraftingQuality("fat", 50f), isLiquid = true },
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                },
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 6,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "toast",
                    amount = 3,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "bread" },
                    new RecipeItem(0f) { quality = new CraftingQuality("cutting", 1f), destroyItem = false },
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 6,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "geojamtoast",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "toast" },
                    new RecipeItem(0.9f) { specific = true, specificId = "geojam" },
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 6,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "numbingjamtoast",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "toast" },
                    new RecipeItem(0.9f) { specific = true, specificId = "numbingjam" },
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 6,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "bananamashtoast",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "toast" },
                    new RecipeItem(0.9f) { specific = true, specificId = "bananamash" },
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 6,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "stonefruitjamtoast",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "toast" },
                    new RecipeItem(0.9f) { specific = true, specificId = "stonefruitjam" },
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 6,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "poppingjamtoast",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "toast" },
                    new RecipeItem(0.9f) { specific = true, specificId = "poppingjam" },
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 6,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "cactusjamtoast",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "toast" },
                    new RecipeItem(0.9f) { specific = true, specificId = "cactusjam" },
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 6,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "suspiciousjamtoast",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "toast" },
                    new RecipeItem(0.9f) { specific = true, specificId = "suspiciousjam" },
                }
            });
            //==================================
            //------- CARDÁPIO DE MASSAS -------
            //==================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 7,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "dough",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(150f) { quality = new CraftingQuality("water", 150f), isLiquid = true  },
                    new RecipeItem(0.9f) { specific = true, specificId = "ryeflour" },
                    new RecipeItem(0f) { quality = new CraftingQuality("hammering", 1f), destroyItem = false },
                }
            });

            //==================================
            //------- CARDÁPIO DE CARNES -------
            //==================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 8,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "beefjerky",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "canvas" },
                    new RecipeItem(0.9f) { quality = new CraftingQuality("meat", 1f), destroyItem = true },
                    new RecipeItem(0f) { quality = new CraftingQuality("cutting", 5f), destroyItem = false },
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });
            RecipeRegistry.Register(new Recipe
            {
                INT = 8,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "kebab",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "stick" },
                    new RecipeItem(0.9f) { quality = new CraftingQuality("meat", 1f), destroyItem = true },
                    new RecipeItem(0.9f) { quality = new CraftingQuality("meat", 1f), destroyItem = true },
                    new RecipeItem(0.9f) { quality = new CraftingQuality("meat", 1f), destroyItem = true },
                    new RecipeItem(0f) { quality = new CraftingQuality("cutting", 5f), destroyItem = false },
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 9,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "sausage",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "string" },
                    new RecipeItem(0.9f) { specific = true, specificId = "internalorgans" },
                    new RecipeItem(0.9f) { quality = new CraftingQuality("meat", 1f), destroyItem = true },
                    new RecipeItem(0.9f) { quality = new CraftingQuality("fat", 25f), isLiquid = true },
                    new RecipeItem(0f) { quality = new CraftingQuality("cutting", 5f), destroyItem = false },
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 9,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "bloodsausage",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "string" },
                    new RecipeItem(0.9f) { specific = true, specificId = "internalorgans" },
                    new RecipeItem(0.9f) { quality = new CraftingQuality("meat", 1f), destroyItem = true },
                    new RecipeItem(25f) { quality = new CraftingQuality("blood", 25f), isLiquid = true },
                    new RecipeItem(0f) { quality = new CraftingQuality("cutting", 5f), destroyItem = false },
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });
            
            //===============================
            //----- CARDÁPIO DE BEBIDAS -----
            //===============================
            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "rosetea",
                    amount = 1,
                    isLiquid = true,
                    resultCondition = 100f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "roseskin" },
                    new RecipeItem(100f) { quality = new CraftingQuality("water", 100f), isLiquid = true  },
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "hellucetea",
                    amount = 1,
                    isLiquid = true,
                    resultCondition = 100f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "helluce" },
                    new RecipeItem(100f) { quality = new CraftingQuality("water", 100f), isLiquid = true  },
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "poptea",
                    amount = 1,
                    isLiquid = true,
                    resultCondition = 100f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "bulbskin" },
                    new RecipeItem(100f) { quality = new CraftingQuality("water", 100f), isLiquid = true },
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });
            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "chocolatesauce",
                    amount = 1,
                    isLiquid = true,
                    resultCondition = 250f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "chocolatebar" },
                    new RecipeItem(100f) { quality = new CraftingQuality("water", 100f), isLiquid = true },
                    new RecipeItem(0f) { quality = new CraftingQuality("sugar", 2f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });

            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "hotsauce",
                    amount = 1,
                    isLiquid = true,
                    resultCondition = 150f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(100f) { quality = new CraftingQuality("water", 100f), isLiquid = true },
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("spicy", 1f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("crushing", 1f), destroyItem = false},
                }
            });

            //=============================
            //----- CARDÁPIO DE DOCES -----
            //=============================
            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "rawsugar",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0f) { quality = new CraftingQuality("sweet", 2f), destroyItem = false },
                    new RecipeItem(0f) { quality = new CraftingQuality("hammering", 1f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });
            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "refinedsugar",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "canvas" },
                    new RecipeItem(0f) { quality = new CraftingQuality("sweet", 4f), destroyItem = false },
                    new RecipeItem(0f) { quality = new CraftingQuality("hammering", 10f), destroyItem = false},
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });
            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "tanghulu",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "bulbskin" },
                    new RecipeItem(0f) { quality = new CraftingQuality("sugar", 2f), destroyItem = false },
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false}
                }
            });
            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "bananasplit",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "banana" },
                    new RecipeItem(0.9f) { specific = true, specificId = "banana" },
                    new RecipeItem(300f) { specific = true, specificId = "icecream", isLiquid = true},
                    new RecipeItem(50f) { specific = true, specificId = "chocolatesauce", isLiquid = true}
                }
            });
            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult
                {
                    id = "donut",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "dough" },
                    new RecipeItem(50f) { specific = true, specificId = "chocolatesauce", isLiquid = true},
                    new RecipeItem(0f) { quality = new CraftingQuality("heatsource", 1f), destroyItem = false},
                    new RecipeItem(50f) { quality = new CraftingQuality("fat", 1f), destroyItem = false},

                }
            });
            //===============================
            //----- UTENSÍLIOS MANEIROS -----
            //===============================
            RecipeRegistry.Register(new Recipe
            {
                INT = 9,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult
                {
                    id = "ingredientpouch",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "canvas" },
                    new RecipeItem(0.9f) { specific = true, specificId = "canvas" },
                    new RecipeItem(0.9f) { specific = true, specificId = "string" },
                    new RecipeItem(0.9f) { specific = true, specificId = "string" },
                    new RecipeItem(0.9f) { specific = true, specificId = "woodpanel" },
                    new RecipeItem(1f) { specific = true, specificId = "flexiglass" },
                    new RecipeItem(50f) { specific = true, specificId = "biochem", isLiquid = true },
                    new RecipeItem(0f) { quality = new CraftingQuality("cutting", 1f), destroyItem = false },
                }
            });
            //=====================================
            RecipeRegistry.Register(new Recipe
            {
                INT = 9,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult
                {
                    id = "spoon",
                    amount = 1,
                    isLiquid = false,
                    resultCondition = 1f
                },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specific = true, specificId = "scrappanel" },
                    new RecipeItem(0f) { quality = new CraftingQuality("cutting", 5f), destroyItem = false },
                    new RecipeItem(0f) { quality = new CraftingQuality("hammering", 1f), destroyItem = false },
                }
            });

            RecipeRegistry.Register(new Recipe
			{
				INT = 12,
				category = Recipes.RecipeCategory.Utilities,
				result = new RecipeResult
				{
					id = "immersionheater",
					amount = 1,
					isLiquid = false,
					resultCondition = 1f
				},
				items = new List<RecipeItem>
				{
					new RecipeItem(0.8f)
					{
						specific = true,
						specificId = "scraptube"
					},
					new RecipeItem(0.8f)
					{
						specific = true,
						specificId = "plasticchunk"
					},
					new RecipeItem(0.8f)
					{
						specific = true,
						specificId = "bundleofwires"
					},
					new RecipeItem(0.8f)
					{
						specific = true,
						specificId = "smallbattery"
					},
					new RecipeItem(10f)
					{
						specific = true,
						specificId = "biochem",
						isLiquid = true
					},
					new RecipeItem(0f)
					{
						quality = new CraftingQuality("cutting", 5f),
						destroyItem = false
					},
					new RecipeItem(0f)
					{
						quality = new CraftingQuality("hammering", 1f),
						destroyItem = false
					}
				}
			});
        }
    }
}
