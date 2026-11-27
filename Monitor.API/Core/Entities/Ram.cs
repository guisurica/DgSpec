using System.Management;
using Monitor.API.Api.DataTransfers;
using Monitor.API.Core.SystemQueries;

namespace Monitor.API.Core.Entities;

internal class Ram
{
    public UInt64 TotalVirtualMemory { get; private set; }
    public UInt64 TotalPhysicalMemory { get; private set; }
    public UInt64 FreePhysicalMemory { get; private set; }
    public UInt64 FreeVirtualMemory { get; private set; }

    public RamInfo GetInfo()
    {
        return new RamInfo
        {
            FreePhysicalMemory = this.FreePhysicalMemory,
            TotalPhysicalMemory = this.TotalPhysicalMemory,
            TotalVirtualMemory = this.TotalVirtualMemory
        };
    }

    public static Ram BuildRamObject(RamBuildObject payload)
    {
        return new Ram(payload);
    }

    public static Ram? Get()
    {
        ManagementObjectSearcher searcher = RootQuery.CallSearcher(RamQueries.Standard);

        Ram? ram = null;

        foreach (ManagementObject service in searcher.Get())
        {
            ram = Ram.BuildRamObject(new RamBuildObject
            {
                FreePhysicalMemory = (UInt64)service["FreePhysicalMemory"],
                FreeVirtualMemory = (UInt64)service["FreeVirtualMemory"],
                TotalPhysicalMemory = (UInt64)service["TotalVisibleMemorySize"],
                TotalVirtualMemory = (UInt64)service["TotalVirtualMemorySize"]
            });
        }

        RootQuery.CloseSearcher(searcher);

        return ram;
    }

    public RamData Map()
    {
        return new RamData
        {
            FreePhysicalMemory = this.FreePhysicalMemory,
            FreeVirtualMemory = this.FreeVirtualMemory,
            TotalPhysicalMemory = this.TotalPhysicalMemory,
            TotalVirtualMemory = this.TotalVirtualMemory
        };
    }

    private Ram(RamBuildObject payload)
    {
        TotalVirtualMemory = payload.TotalVirtualMemory;
        TotalPhysicalMemory = payload.TotalPhysicalMemory;
        FreePhysicalMemory = payload.FreePhysicalMemory;
        FreeVirtualMemory = payload.FreeVirtualMemory;
    }
    
}

internal struct RamBuildObject
{
    public UInt64 TotalVirtualMemory { get; set; }
    public UInt64 TotalPhysicalMemory { get; set; }
    public UInt64 FreePhysicalMemory { get; set; }
    public UInt64 FreeVirtualMemory { get; set; }

}

internal struct RamInfo
{
    public UInt64 TotalVirtualMemory { get; set; }
    public UInt64 TotalPhysicalMemory { get; set; }
    public UInt64 FreePhysicalMemory { get; set; }
    public UInt64 FreeVirtualMemory { get; set; }
 
}
