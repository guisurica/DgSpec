using Monitor.API.Api.DataTransfers;
using Monitor.API.Api.Interfaces;
using Monitor.API.Core.Entities;

namespace Monitor.API.Api;

public class CpuApi : ICpuApi
{
    public CpuData? Get()
    {
        Cpu? cpu = Cpu.Get();

        if (cpu == null) return null;

        return cpu.Map();
    }
}