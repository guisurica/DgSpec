using Monitor.API.Api.DataTransfers;
using Monitor.API.Api.Interfaces;
using Monitor.API.Core.Entities;

namespace Monitor.API.Api;

public class RamApi : IRamApi
{
    public RamData? Get()
    {
        Ram? ram = Ram.Get();

        if (ram == null) return null;

        RamData? data = ram.Map();

        data.FreePhysicalMemory = ConvertGB(data.FreePhysicalMemory);
        data.FreeVirtualMemory = ConvertGB(data.FreeVirtualMemory);
        data.TotalVirtualMemory = ConvertGB(data.TotalVirtualMemory);
        data.TotalPhysicalMemory = ConvertGB(data.TotalPhysicalMemory);

        return data;
    }

    private double ConvertGB(double spaceInKb)
    {
        return System.Math.Round((double)spaceInKb / (1024 * 1024), 2);
    }
}