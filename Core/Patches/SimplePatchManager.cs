using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EnterTheGungeonTogether.Core.Patches.Stubs;
using EnterTheGungeonTogether.Core.Stubs;
using HarmonyLib;
using InControl;
using UnityEngine;

namespace EnterTheGungeonTogether.Core.Patches;
public class SimplePatchManager : LoadOnAwake, LoadOnEnable {
    private readonly Harmony harmonyInstance = new Harmony(PluginInfo.GUID);
    private readonly List<Type> loadedPatches = new List<Type>();

    public void Awake() {
        Type awakeType = typeof(PatchOnAwake);
        Type enableType = typeof(PatchOnEnable);

        foreach (var type in Assembly.GetExecutingAssembly().GetTypes().Where(t => t.IsClass)) {
            Type[] interfaces = type.GetInterfaces();

            if (interfaces.Contains(awakeType) || interfaces.Contains(enableType)) {
                loadedPatches.Add(type);
            }
        }
        Debug.Log($"Patching: {loadedPatches.Count}");

        EnablePatches(typeof(PatchOnAwake));
    }

    public void Enable() {
        EnablePatches(typeof(PatchOnEnable));
    }

    public void EnablePatches(Type patchType) {
        foreach (var patch in loadedPatches) {
            if (patch.GetInterfaces().Contains(patchType)) {
                try {
                    Debug.Log("Patching Class");
                    harmonyInstance.CreateClassProcessor(patch).Patch();
                } catch (Exception e) {
                    Debug.LogError($"Failed create to patch for {patch.FullName}: {e}");
                }
            }
        }
    }

    
}
