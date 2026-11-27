using Monitor.API.Api.Interfaces;

namespace Monitor.API.Api;

public class ProcessApi : IProcessApi
{
    public ICollection<ProcessData?> Get()
    {
        ICollection<Process?> processes = Process.Get();

        if (processes.Count() <= 0 || processes == null) return [];

        ICollection<ProcessData?> data = Process.Map(processes);

        return data;
    }
}