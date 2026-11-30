using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using LAN.Patches;
using LAN.Services;
using LAN.Nodes;
using BaseLib.Patches.Hooks;
using MegaCrit.Sts2.Core.Helpers;

namespace LAN.Patches;

[HarmonyPatch]
public static class MultiplayerSubmenuPatch
{
    public static NMultiplayerSubmenu multiplayerSubmenu;
    public static NMultiplayerHostSubmenu lanSubmenu;
    public static NJoinFriendScreen? joinLanSubmenu;
    public static NSubmenuStack submenuStack;

    [HarmonyPatch(typeof(NSubmenu), nameof(NSubmenu.SetStack))]
    [HarmonyPostfix]
    private static void AfterSetStack(
        NSubmenu __instance,
        NSubmenuStack stack)
    {
        if (__instance is NMultiplayerSubmenu)
            submenuStack = stack;
    }

    [HarmonyPatch(typeof(NMultiplayerSubmenu), nameof(NMultiplayerSubmenu._Ready))]
    [HarmonyPostfix]
    private static void AfterMultiplayerSubmenuReady(
        NMultiplayerSubmenu __instance)
    {
        multiplayerSubmenu = __instance;

        try
        {
            var buttonScene = GD.Load<PackedScene>(
                "res://scenes/ui/submenu_button.tscn"
            );

            if (buttonScene == null)
            {
                Log.Error("Failed to load submenu button scene!");
                return;
            }

            var grid = multiplayerSubmenu.GetChild<HBoxContainer>(0);

            if (grid == null)
            {
                Log.Error("Failed to find submenu button container!");
                return;
            }

            var originalButton = grid.GetChild<NSubmenuButton>(0);

            var hostButton = buttonScene.Instantiate<NSubmenuButton>();
            hostButton.CustomMinimumSize = originalButton.CustomMinimumSize;
            hostButton.GetChild<Label>(3).Text = "Host LAN";
            hostButton.GetChild<MegaRichTextLabel>(4).Text =
                "Host for your friends on LAN";

            hostButton.MouseReleased += OnHostLanPressed;
            grid.AddChild(hostButton);

            var joinButton = buttonScene.Instantiate<NSubmenuButton>();
            joinButton.CustomMinimumSize = originalButton.CustomMinimumSize;
            joinButton.GetChild<Label>(3).Text = "Join LAN";
            joinButton.GetChild<MegaRichTextLabel>(4).Text =
                "Join your friends on LAN";

            joinButton.MouseReleased += OnJoinLanPressed;
            grid.AddChild(joinButton);
        }
        catch (Exception e)
        {
            Log.Error($"Multiplayer submenu exception: {e}");
        }
    }

    private static void OnHostLanPressed(InputEvent inputEvent)
    {
        try
        {
            var scene = GD.Load<PackedScene>(
                "res://scenes/screens/multiplayer_host_submenu.tscn"
            );

            lanSubmenu = scene.Instantiate<NMultiplayerHostSubmenu>();

            lanSubmenu.Visible = false;
            multiplayerSubmenu.GetParent().AddChild(lanSubmenu);

            submenuStack.Push(lanSubmenu);
        }
        catch (Exception e)
        {
            Log.Error($"Host LAN exception: {e}");
        }
    }

    private static void OnJoinLanPressed(InputEvent inputEvent)
    {
        try
        {
            var scene = GD.Load<PackedScene>(
                "res://scenes/screens/join_friend_submenu.tscn"
            );
            joinLanSubmenu = scene.Instantiate<NJoinFriendScreen>();
            joinLanSubmenu.Visible = false;
            multiplayerSubmenu.GetParent().AddChild(joinLanSubmenu);
            Modify(joinLanSubmenu);

            submenuStack.Push(joinLanSubmenu);
        }
        catch (Exception e)
        {
            Log.Error($"Join LAN exception: {e}");
        }
    }
    private static LineEdit? _ipInput;
    private static LineEdit? _portInput;
    private static Button? _connectButton;
    private static void Modify(NJoinFriendScreen screen)
    {
        foreach (Node? child in screen.GetChildren())
        {
            if (child.Name != "BackButton")
                screen.RemoveChild(child);
        }
        var container = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(400, 0),
            Alignment = BoxContainer.AlignmentMode.Center
        };
        _ipInput = new LineEdit
        {
            PlaceholderText = "127.0.0.1",
            CustomMinimumSize = new Vector2(400, 50)
        };
        _portInput = new LineEdit
        {
            PlaceholderText = "33771",
            CustomMinimumSize = new Vector2(400, 50)
        };
        _connectButton = new Button
        {
            Text = "Connect",
            CustomMinimumSize = new Vector2(400, 50)
        };
        container.AddChild(_ipInput);
        container.AddChild(_portInput);
        container.AddChild(_connectButton);

        screen.AddChild(container);

        _connectButton.Pressed += OnConnectPressed;
    }
    private static void OnConnectPressed()
    {
        if (_ipInput == null ||
            _portInput == null ||
            _connectButton == null)
        {
            return;
        }
        string ipText = _ipInput.Text.Trim();
        string portText = _portInput.Text.Trim();

        if (!ushort.TryParse(portText, out ushort port))
        {
            port = 33771;
        }

        if (string.IsNullOrWhiteSpace(ipText))
        {
            ipText = "127.0.0.1";
        }

        _connectButton.Disabled = true;

        try
        {
            LanJoinService.JoinLanGame(ipText, port);
        }
        catch (Exception e)
        {
            Log.Error($"LAN connection failed: {e}");
            _connectButton.Disabled = false;
        }
    }
}
