using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit;
using LAN;

[ModInitializer(nameof(Initialize))]
public partial class Main : Node
{
    public const string ModId = "STS2-LAN";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        Log.Initialize(Logger);

        var assembly = Assembly.GetExecutingAssembly();

        Harmony harmony = new(ModId);

        harmony.PatchAll(assembly);

        Log.Debug("Harmony patched!");
    }
}
