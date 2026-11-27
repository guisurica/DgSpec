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

    public static Process? Get()
    {
        ManagementObjectSearcher searcher = RootQuery.CallSearcher(ProcessQueries.Standard);

        Process? process = null;

        foreach (ManagementObject service in searcher.Get())
        {
            process = Process.BuildProcessObject(new ProcessBuildObject
            {
                Caption = (string)service["Caption"],
                Id = (UInt32)service["ProcessId"],
                Name = (string)service["Name"]
            });
        }

        RootQuery.CloseSearcher(searcher);

        return process;
    }

    public static Process BuildProcessObject(ProcessBuildObject process)
    {
        return new Process(process);
    }

    public ProcessData Map()
    {
        return new ProcessData
        {
            Caption = this.Caption,
            Id = this.Id,
            Name = this.Name
        };
    }

}

internal struct ProcessBuildObject
{
    public string Name { get; set; }
    public string Caption { get; set; }
    public UInt32 Id { get; set; } 
}