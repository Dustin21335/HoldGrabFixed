using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System.Reflection;

namespace HoldGrabFixed
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        internal new static ManualLogSource Logger;

        internal static ConfigEntry<bool> ConfigEnabled;
        internal static ConfigEntry<float> ConfigGrabHoldTime;
        internal static ConfigEntry<bool> ConfigDebug;

        private void Awake()
        {
            Logger = base.Logger;
            ConfigEnabled = Config.Bind("GrabHoldFixed", "Enabled", true, "Whether the hold grab functionality is enabled.");
            ConfigGrabHoldTime = Config.Bind("GrabHoldFixed", "HoldTime", 0.1f, "Time required to hold Interact to pick up items.");
            ConfigDebug = Config.Bind("GrabHoldFixed", "Debug", false, "Whether to enable debug logging.");
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
            Logger.LogInfo($"{MyPluginInfo.PLUGIN_NAME} v{MyPluginInfo.PLUGIN_VERSION} is loaded!");
        }
    }
}
