namespace Monitor.API.Api.DataTransfers;

public record RamData
{
    public double TotalVirtualMemory { get; set; }
    public double TotalPhysicalMemory { get; set; }
    public double FreePhysicalMemory { get; set; }
    public double FreeVirtualMemory { get; set; }
}