using Godot;
using MegaCrit.Sts2.Core.Logging;

namespace LAN;
public static class Log
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    public static MegaCrit.Sts2.Core.Logging.Logger Logger;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public static void Initialize(MegaCrit.Sts2.Core.Logging.Logger _logger)
    {
        Logger = _logger;
        Logger.Debug("Log started!");
    }
    public static void Debug(string str)
    {
        Logger.Debug(str);
    }
    public static void Err(string str)
    {
        Logger.Error(str);
    }
    public static void Info(string str)
    {
        Logger.Info(str);
    }

    internal static void Error(string v)
    {
        throw new NotImplementedException();
    }
}