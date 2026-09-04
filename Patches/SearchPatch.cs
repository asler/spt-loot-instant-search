using EFT;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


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

            if(!__instance._searchedItems.Contains(item))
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
        static void Prefix(SearchableView __instance, IPlayerSearchController ____searchController, SearchableItem ____item)
        {
            ____searchController.SetItemAsKnown(____item, false);
        }
    }

    internal class SearchPatch3 : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(SearchableView), nameof(SearchableView.Show));
        }

        [PatchPostfix]
        static void Postfix(SearchableView __instance, PlayerSearchController ____searchController)
        {
            if (__instance != null && ____searchController != null){
                __instance.CG_Start();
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
            if (!__instance._searchedItems.Contains(searchableItem)) 
            {
                __instance.SetItemAsSearched(searchableItem);
            }
        }
    }

    //optimization for patch2
    internal class SearchPatch6 : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {

            return AccessTools.Method(typeof(ActiveSearchController), nameof(ActiveSearchController.SetItemAsKnown));
        }

        [PatchPrefix]
        static bool Prefix(ActiveSearchController __instance, Item item)
        {
            /*if (__instance.hashSet_2.Contains(item))
            {
                return false;
            }
            __instance.hashSet_2.Add(item);
            return true;*/

            if (__instance.DiscoverItem(item))
            {
                SearchController searchController = __instance as SearchController;
                searchController.InvokeItemFound(item);
            }

            return false;
        }
    }

    internal class AttentionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {

            return AccessTools.Method(typeof(SkillManager), nameof(SkillManager.method_2));
        }

        [PatchPostfix]
        static void Postfix(SkillManager __instance)
        {
            __instance.AttentionEliteLuckySearch.Elite(0f).PerLevel(0f);
        }
    }
}
