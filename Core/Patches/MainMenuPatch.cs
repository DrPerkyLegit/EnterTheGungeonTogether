using EnterTheGungeonTogether.Core.Patches.Stubs;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace EnterTheGungeonTogether.Core.Patches;
public class MainMenuPatch {

    [HarmonyPatch(typeof(dfGUIManager), "OnEnable")]
    public class dfGUIManager_Patch : PatchOnAwake {
        private static void Postfix(dfGUIManager __instance) {
            Debug.Log($"dfGUIManager OnEnable called for: {__instance.name}");
        }
    }

}
