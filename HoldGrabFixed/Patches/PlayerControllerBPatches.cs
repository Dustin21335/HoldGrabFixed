using GameNetcodeStuff;
using HarmonyLib;
using System.Reflection;
using UnityEngine;

namespace HoldGrabFixed.Patches
{
    [HarmonyPatch(typeof(PlayerControllerB))]
    public class PlayerControllerBPatches
    {
        private static float _grabTimer;

        private static readonly AccessTools.FieldRef<PlayerControllerB, bool> ThrowingObject = AccessTools.FieldRefAccess<PlayerControllerB, bool>("throwingObject");
        private static readonly AccessTools.FieldRef<PlayerControllerB, float> TimeSinceSwitchingSlots = AccessTools.FieldRefAccess<PlayerControllerB, float>("timeSinceSwitchingSlots");
        private static readonly AccessTools.FieldRef<PlayerControllerB, bool> WaitingToDropItem = AccessTools.FieldRefAccess<PlayerControllerB, bool>("waitingToDropItem");
        private static readonly MethodInfo BeginGrabObject = AccessTools.Method(typeof(PlayerControllerB), "BeginGrabObject");

        private static void DebugLog(string message)
        {
            if (Plugin.ConfigDebug.Value) Plugin.Logger.LogInfo(message);
        }

        // ReSharper disable once InconsistentNaming
        [HarmonyPatch("ClickHoldInteraction"), HarmonyPostfix]
        private static void ClickHoldPostfix(PlayerControllerB __instance)
        {
            if (!Plugin.ConfigEnabled.Value || !__instance.IsOwner) return;
            if (!__instance.isHoldingInteract)
            {
                if (_grabTimer > 0f) DebugLog("Interact released, cancelling grab.");
                _grabTimer = 0f;
                return;
            }
            if (!__instance.isPlayerControlled || __instance.isPlayerDead || TimeSinceSwitchingSlots(__instance) < 0.2f
                || __instance.inSpecialMenu || __instance.isGrabbingObjectAnimation || __instance.isTypingChat
                || __instance.inTerminalMenu || ThrowingObject(__instance) || __instance.IsInspectingItem
                || __instance.inAnimationWithEnemy != null || __instance.jetpackControls || __instance.disablingJetpackControls
                || __instance.activatingItem || WaitingToDropItem(__instance) || StartOfRound.Instance.suckingPlayersOutOfShip)
            {
                if (_grabTimer > 0f) DebugLog("Cannot grab right now, resetting timer.");
                _grabTimer = 0f;
                return;
            }
            if (__instance.hoveringOverTrigger != null)
            {
                if (_grabTimer > 0f) DebugLog("Interactable detected, resetting grab timer.");
                _grabTimer = 0f;
                return;
            }
            if (_grabTimer == 0f) DebugLog("Holding Interact to grab.");
            _grabTimer += Time.deltaTime;
            if (_grabTimer < Plugin.ConfigGrabHoldTime.Value) return;
            DebugLog("Hold time reached, grabbing object.");
            _grabTimer = 0f;
            BeginGrabObject?.Invoke(__instance, null);
        }
    }
}