
using System;
using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using LAN.Services;
using static System.Net.Mime.MediaTypeNames;

namespace LAN.Nodes;

[Obsolete]
public partial class NJoinLanSubmenu : NJoinFriendScreen
{
    private LineEdit _ipInput;
    private LineEdit _portInput;
    private Button _connectButton;

    protected override Control InitialFocusedControl => _ipInput;

    public override void _Ready()
    {
        BuildInterface();
    }

    private void BuildInterface()
    {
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

        AddChild(container);

        _connectButton.Pressed += OnConnectPressed;
    }

    private void OnConnectPressed()
    {
        string ip = _ipInput.Text.Trim();
        string portText = _portInput.Text.Trim();

        if (!ushort.TryParse(portText, out ushort port))
        {
            Log.Error("Invalid LAN port!");
            return;
        }

        if (string.IsNullOrWhiteSpace(ip))
        {
            Log.Error("IP address cannot be empty!");
            return;
        }

        _connectButton.Disabled = true;

        try
        {
            LanJoinService.JoinLanGame(ip, port);
        }
        catch (Exception e)
        {
            Log.Error($"LAN connection failed: {e}");
            _connectButton.Disabled = false;
        }
    }
}