using BepInEx;
using EnterTheGungeonTogether.Core.Stubs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace EnterTheGungeonTogether.Core;

public static class PluginInfo {
    public const string GUID = "dev.drperky.etg.EnterTheGungeonTogether";
    public const string NAME = "EnterTheGungeonTogether";
    public const string VERSION = "1.0.0";
}

[BepInPlugin(PluginInfo.GUID, PluginInfo.NAME, PluginInfo.VERSION)]
public class EtGTogetherPlugin : BaseUnityPlugin {
    private List<object> loadedTempObjects = new List<object>();

    public void Awake() {
        this.LoadObjects(typeof(LoadOnAwake));
    }

    public void OnEnable() {
        this.LoadObjects(typeof(LoadOnEnable));
    }

    private void LoadObjects(Type loadType) {
        Type loadOnAwakeType = typeof(LoadOnAwake);
        Type loadOnEnableType = typeof(LoadOnEnable);
        try {
            foreach (var type in Assembly.GetExecutingAssembly().GetTypes().Where(t => t.IsClass && t.GetInterfaces().Contains(loadType))) {
                if (loadType == loadOnAwakeType) {
                    var newObject = (LoadOnAwake)Activator.CreateInstance(type);
                    newObject!.Awake();
                    loadedTempObjects.Add(newObject);
                } else if (loadType == loadOnEnableType) {
                    var newObject = (LoadOnEnable)Activator.CreateInstance(type);
                    newObject!.Enable();
                    loadedTempObjects.Add(newObject);
                } else {
                    Logger.LogError($"Trying to load objects from unhandled type: {loadType.FullName}");
                }
            }
        } catch (Exception e) {
            Logger.LogError(e);
        }
        
    }
}
