
using System;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Connection;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens.Blitz;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Nodes.Screens.CustomRun;
using MegaCrit.Sts2.Core.Nodes.Screens.DailyRun;
using MegaCrit.Sts2.Core.Nodes.Screens.Dread;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Runs;

namespace LAN.Services;

public static class LanHostService
{
    private const ushort LanPort = 33771;
    private const int MaxPlayers = 4;

    public static async Task StartHostAsync(
        GameMode gameMode,
        Control loadingOverlay,
        NSubmenuStack stack)
    {
        loadingOverlay.Visible = true;

        try
        {
            var netService = new NetHostGameService(
                PeerVersionInfo.LocalDefault()
            );

            NetErrorInfo? error = netService.StartENetHost(
                LanPort,
                MaxPlayers
            );

            if (error.HasValue)
            {
                var popup = NErrorPopup.Create(error.Value);

                if (popup != null)
                    NModalContainer.Instance?.Add(popup);

                return;
            }

            switch (gameMode)
            {
                case GameMode.Standard:
                {
                    var screen =
                        stack.GetSubmenuType<NCharacterSelectScreen>();

                    screen.InitializeMultiplayerAsHost(
                        netService,
                        MaxPlayers
                    );

                    stack.Push(screen);
                    break;
                }

                case GameMode.Daily:
                {
                    var screen =
                        stack.GetSubmenuType<NDailyRunScreen>();

                    screen.InitializeMultiplayerAsHost(netService);
                    stack.Push(screen);
                    break;
                }

                case GameMode.Blitz:
                {
                    var screen =
                        stack.GetSubmenuType<NBlitzScreen>();

                    screen.InitializeMultiplayerAsHost(
                        netService,
                        MaxPlayers
                    );

                    stack.Push(screen);
                    break;
                }

                case GameMode.Dread:
                {
                    var screen =
                        stack.GetSubmenuType<NDreadScreen>();

                    screen.InitializeMultiplayerAsHost(
                        netService,
                        MaxPlayers
                    );

                    stack.Push(screen);
                    break;
                }
                
                case GameMode.None:
                {
                    var screen =
                        stack.GetSubmenuType<NCustomRunScreen>();

                    screen.InitializeMultiplayerAsHost(
                        netService,
                        MaxPlayers
                    );

                    stack.Push(screen);
                    break;
                }
            }
        }
        catch (Exception e)
        {
            Log.Error($"LAN hosting failed: {e}");

            var popup = NErrorPopup.Create(
                new NetErrorInfo(
                    NetError.InternalError,
                    selfInitiated: false
                )
            );

            if (popup != null)
                NModalContainer.Instance?.Add(popup);
        }
        finally
        {
            loadingOverlay.Visible = false;
        }

        await Task.CompletedTask;
    }
}
