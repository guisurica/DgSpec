namespace Monitor.API.Core.SystemQueries;

internal class RamQueries
{
    public static string Standard => @"SELECT TotalVirtualMemorySize, TotalVisibleMemorySize, FreePhysicalMemory, FreeVirtualMemory FROM Win32_OperatingSystem";
}