using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.Reflection.Il2Cpp;

namespace LootInstantSearch.Patches
{
    internal class SearchPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ActiveSearchController), nameof(ActiveSearchController.IsItemKnown));
        }

        [PatchPrefix]
        static void Prefix(ActiveSearchController __instance, Item item)
        {
            if (__instance == null || __instance._searchedItems == null) return;

            {
                __instance.SetItemAsKnown(item, true);
            }
        }
    }

    internal class SearchPatch2 : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(SearchableView), nameof(SearchableView.UpdateSearchState));
        }

        [PatchPrefix]
        static void Prefix(SearchableView __instance)
        {
            if (__instance == null || __instance._searchController == null || __instance._item == null) return;

            __instance._searchController.SetItemAsKnown(__instance._item, false);
        }
    }

    internal class SearchPatch3 : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(SearchableView), nameof(SearchableView.Show));
        }

        [PatchPostfix]
        static void Postfix(SearchableView __instance)
        {
            if (__instance != null && __instance._searchController != null)
            {
                __instance._searchController.SearchContents(__instance._item);
            }
        }
    }

    internal class SearchPatch4 : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(PlayerSearchController), nameof(PlayerSearchController.ContainsUnknownItems));
        }

        [PatchPrefix]
        static bool Prefix(ref bool __result)
        {
            __result = false;
            return false;
        }
    }

    internal class SearchPatch5 : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(PlayerSearchController), nameof(PlayerSearchController.SearchContents));
        }

        [PatchPrefix]
        static void Prefix(PlayerSearchController __instance, SearchableItem searchableItem)
        {
            if (__instance == null || __instance._searchedItems == null) return;

            if (!__instance._searchedItems.Contains(searchableItem))
            {
                __instance.SetItemAsSearched(searchableItem);
            }
        }
    }

    internal class SearchPatch6 : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ActiveSearchController), nameof(ActiveSearchController.SetItemAsKnown));
        }

        [PatchPrefix]
        static bool Prefix(ActiveSearchController __instance, Item item)
        {
            if (__instance != null && __instance.DiscoverItem(item))
            {
                if (__instance is SearchController searchController)
                {
                    searchController.InvokeItemFound(item);
                }
            }

            return false;
        }
    }

    internal class AttentionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(SkillManager), nameof(SkillManager.CreateMental));
        }

        [PatchPostfix]
        static void Postfix(SkillManager __instance)
        {
            __instance?.AttentionEliteLuckySearch?.Elite(0f).PerLevel(0f);
        }
    }
}
