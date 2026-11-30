
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Runs;

namespace LAN.Patches;

[HarmonyPatch(
    typeof(NMultiplayerHostSubmenu),
    nameof(NMultiplayerHostSubmenu.StartHost)
)]
public static class LanStartHostPatch
{
    [HarmonyPrefix]
    public static bool Prefix(
        NMultiplayerHostSubmenu __instance,
        GameMode gameMode)
    {
        if (__instance != MultiplayerSubmenuPatch.lanSubmenu)
            return true;

        TaskHelper.RunSafely(
            Services.LanHostService.StartHostAsync(
                gameMode,
                __instance.GetNode<Control>("%LoadingOverlay"),
                MultiplayerSubmenuPatch.submenuStack!
            )
        );

        return false;
    }
}
