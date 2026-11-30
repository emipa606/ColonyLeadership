using Verse;

namespace Nandonalt_ColonyLeadership.Util;

internal static class Logger
{
    public static void log(string str, LogType logTypeType = LogType.INFO)
    {
        switch (logTypeType)
        {
            case LogType.INFO:
                Log.Message(str);
                break;
            case LogType.DEBUG:
                Log.Message("[DEBUG] " + str);
                break;
            case LogType.NONFATAL:
                Log.Warning(str);
                break;
            case LogType.FATAL:
                Log.Error(str);
                break;
        }
    }
}