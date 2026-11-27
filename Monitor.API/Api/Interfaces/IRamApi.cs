using Monitor.API.Api.DataTransfers;

namespace Monitor.API.Api.Interfaces;

public interface IRamApi
{
    public RamData? Get();
}