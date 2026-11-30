
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Connection;
using MegaCrit.Sts2.Core.Nodes;

namespace LAN.Services;

public static class LanJoinService
{
    public static void JoinLanGame(string ip, ushort port)
    {
        IClientConnectionInitializer initializer =
            new ENetClientConnectionInitializer(
                GenerateNetId(),
                ip,
                port);
        if (NGame.Instance?.MainMenu != null)
        {
            NGame.Instance.MainMenu.JoinGame(initializer);
        }
        else
        {
            Log.Err("Main menu was null!");
        }
    }

    private static ulong GenerateNetId()
    {
        Random r = new();
        return (ulong)r.NextInt64();
    }
}
