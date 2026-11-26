using Monitor.API.Api.DataTransfers;

namespace Monitor.API.Api;

public interface ICpuApi
{
    public CpuData? Get();
}