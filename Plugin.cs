using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Comfort.Logs;
using EFT.Communications;
using LootInstantSearch.Patches;

namespace LootInstantSearch
{
    [BepInPlugin("com.wizard.lootinstantsearch", "Wizard.LootInstantSearch", "1.1.0")]
    public class Plugin : BasePlugin
    {
        public static ManualLogSource LogSource;

        public override void Load()
        {
            LogSource = Log;
            LogSource.LogInfo("LootInstantSearch loaded!");

            new AttentionPatch().Enable();
            new SearchPatch().Enable();
            new SearchPatch2().Enable();
            new SearchPatch3().Enable();
            new SearchPatch4().Enable();
            new SearchPatch5().Enable();
            new SearchPatch6().Enable();
        }

        private static HashSet<string> AlreadyThrownPatches = new HashSet<string>();
        public static Exception ShowErrorNotif(Exception ex)
        {
            if (!AlreadyThrownPatches.Add(ex.Source))
            {
                return ex;
            }

            NotificationManager.DisplayWarningNotification(
                $"Seion.Iof thew an exception. Perhaps version incompatibility? Exception: {ex.Message}",
                duration: ENotificationDurationType.Infinite
            );

            return ex;
        }
    }
}
