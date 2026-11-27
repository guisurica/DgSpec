using System.Management;
using Monitor.API.Core.SystemQueries;

internal class Process
{
    public string Name { get; private set; } = null!;
    public string Caption { get; private set; } = null!;
    public UInt32 Id { get; private set; }

    private Process(ProcessBuildObject process)
    {
        Name = process.Name;
        Caption = process.Caption;
        Id = process.Id;
    }

    public static ICollection<Process?> Get()
    {
        ManagementObjectSearcher searcher = RootQuery.CallSearcher(ProcessQueries.Standard);

        Process[] processes = new Process[200];
        int counter = 0;

        foreach (ManagementObject service in searcher.Get())
        {

            if (counter > processes.Length - 1) break;

            Process process = Process.BuildProcessObject(new ProcessBuildObject
            {
                Caption = (string)service["Caption"],
                Id = (UInt32)service["ProcessId"],
                Name = (string)service["Name"]
            });

            processes[counter] = process;
            counter++;
        }

        RootQuery.CloseSearcher(searcher);

        return processes;
    }

    public static Process BuildProcessObject(ProcessBuildObject process)
    {
        return new Process(process);
    }

    public static ICollection<ProcessData?> Map(ICollection<Process> processes)
    {
        return processes.Select(process => new ProcessData
        {
            Caption = process.Caption,
            Id = process.Id,
            Name = process.Name
        }).ToArray();
    }

}

internal record ProcessBuildObject
{
    public string Name { get; init; }
    public string Caption { get; init; }
    public UInt32 Id { get; set; } 
}