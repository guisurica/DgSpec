namespace Monitor.API.Core.SystemQueries;

internal static class CpuQueries
{
    public static string Standard => @"SELECT MaxClockSpeed, CurrentClockSpeed, Name, Manufacturer, Architecture, Family, NumberOfCores, ThreadCount FROM Win32_Processor";
}