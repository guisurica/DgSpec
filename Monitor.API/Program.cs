using Monitor.API.Api;
using Monitor.API.Api.DataTransfers;

ICpuApi cpuApi = new CpuApi();

CpuData? cpuData = cpuApi.Get();

if (cpuData == null)
    throw new ArgumentNullException("Cpu not found or unavaiable");

Console.WriteLine($"Cpu name: {cpuData.Name} | Cpu arch: {cpuData.Architecture}");