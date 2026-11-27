using Monitor.API.Api.DataTransfers;

namespace Monitor.API.Api.Interfaces;

public interface ICpuApi
{
    public CpuData? Get();
}