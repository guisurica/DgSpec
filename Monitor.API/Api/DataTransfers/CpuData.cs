namespace Monitor.API.Api.DataTransfers;

public record CpuData
{
    public string Architecture { get; set; } = null!;
    public string Manufacturer { get; set; } = null!;
    public string Name { get; set; } = null!;
    public UInt32 MaxClockSpeed { get; set; }
    public UInt32 CurrentClockSpeed { get; set; }
    public UInt32 NumbersOfCores { get; set; }
    public UInt32 Threads { get; set; }
    public string Family { get; set; } = null!;
}