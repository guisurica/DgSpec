using Monitor.API.Api.Interfaces;

namespace Monitor.API.Api;

public class ProcessApi : IProcessApi
{
    public ProcessData? Get()
    {
        Process? process = Process.Get();

        if (process == null) return null;

        ProcessData? data = process.Map();

        return data;
    }
}