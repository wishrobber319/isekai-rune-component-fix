using System.Collections.Generic;
using HarmonyLib;
using IsekaiLeveling.Forge;
using RimWorld;
using Verse;

namespace IsekaiRuneComponentFix
{
    [StaticConstructorOnStartup]
    public static class IsekaiRuneComponentFixMod
    {
        static IsekaiRuneComponentFixMod()
        {
            new Harmony("wishRobber.isekairunecomponentfix").PatchAll();
            // Apply once at startup using the currently configured component.
            RuneComponentSync.Apply();
        }
    }

    // Isekai's "Refinement Component Def" setting only feeds the forge (via ForgeUtility). The
    // Runic Station's rune recipes hardcode ComponentIndustrial in XML, so they ignore it. We swap
    // that component in those recipes' ingredient filters to match ForgeUtility.RefinementComponent,
    // and re-apply whenever the setting changes so the station tracks the forge live.
    [HarmonyPatch(typeof(ForgeUtility), nameof(ForgeUtility.RefreshRefinementComponent))]
    public static class Patch_ForgeUtility_RefreshRefinementComponent
    {
        public static void Postfix()
        {
            RuneComponentSync.Apply();
        }
    }

    public static class RuneComponentSync
    {
        private const string RunicStationDefName = "Isekai_RunicStation";

        // The component currently allowed in the rune recipe filters. Starts as the XML default.
        private static ThingDef _applied;
        private static List<ThingFilter> _filters;

        public static void Apply()
        {
            ThingDef baseline = ThingDefOf.ComponentIndustrial;
            if (_applied == null)
            {
                _applied = baseline;
            }

            ThingDef target = ForgeUtility.RefinementComponent ?? baseline;

            if (_filters == null)
            {
                _filters = CollectRuneComponentFilters(baseline);
            }

            if (target == _applied || _filters.Count == 0)
            {
                return;
            }

            foreach (ThingFilter filter in _filters)
            {
                filter.SetAllow(_applied, false);
                filter.SetAllow(target, true);
            }

            _applied = target;
        }

        // Gathers every ingredient/fixed filter on Runic Station recipes that allows the baseline
        // component, so we only touch the component slot and leave mana essence etc. alone.
        private static List<ThingFilter> CollectRuneComponentFilters(ThingDef baseline)
        {
            var filters = new List<ThingFilter>();
            ThingDef station = DefDatabase<ThingDef>.GetNamedSilentFail(RunicStationDefName);
            if (station == null || baseline == null)
            {
                return filters;
            }

            foreach (RecipeDef recipe in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                if (recipe.recipeUsers == null || !recipe.recipeUsers.Contains(station))
                {
                    continue;
                }

                if (recipe.fixedIngredientFilter != null && recipe.fixedIngredientFilter.Allows(baseline))
                {
                    filters.Add(recipe.fixedIngredientFilter);
                }

                if (recipe.ingredients != null)
                {
                    foreach (IngredientCount ingredient in recipe.ingredients)
                    {
                        if (ingredient.filter != null && ingredient.filter.Allows(baseline))
                        {
                            filters.Add(ingredient.filter);
                        }
                    }
                }
            }

            return filters;
        }
    }
}
