using Monitor.API.Api.Interfaces;
using Monitor.API.Api.DataTransfers;
using System.Windows;
using Monitor.API.Api;

namespace DgMonitor.Frontend;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>

public class MainWindowData
{
    public double TotalVirtualMemory { get; set; }
    public double TotalPhysicalMemory { get; set; }
    public double FreePhysicalMemory { get; set; }
    public double FreeVirtualMemory { get; set; }
    
    public string Architecture { get; set; } = null!;
    public string Manufacturer { get; set; } = null!;
    public string Name { get; set; } = null!;
    public UInt32 MaxClockSpeed { get; set; }
    public UInt32 CurrentClockSpeed { get; set; }
    public UInt32 NumbersOfCores { get; set; }
    public UInt32 Threads { get; set; }
    public string Family { get; set; } = null!;

    public ICollection<ProcessData> Processes { get; set; } = new ProcessData[10];

    public MainWindowData(CpuData cpuData, RamData ramData, ICollection<ProcessData> processes)
    {
        Architecture = cpuData.Architecture;
        Manufacturer = cpuData.Manufacturer;
        Name = cpuData.Name;
        MaxClockSpeed = cpuData.MaxClockSpeed;
        CurrentClockSpeed = cpuData.CurrentClockSpeed;
        NumbersOfCores = cpuData.NumbersOfCores;
        Threads = cpuData.Threads;
        Family = cpuData.Family;

        TotalVirtualMemory = ramData.TotalVirtualMemory;
        TotalPhysicalMemory = ramData.TotalPhysicalMemory;
        FreePhysicalMemory = ramData.FreePhysicalMemory;
        FreeVirtualMemory = ramData.FreeVirtualMemory;

        Processes = processes;
    }
}

public partial class MainWindow : Window
{
    private readonly ICpuApi _cpuApi = new CpuApi();
    private readonly IRamApi _ramApi = new RamApi();
    private readonly IProcessApi _processApi = new ProcessApi();

    private MainWindowData data;

    public MainWindow()
    {
        InitializeComponent();

        CpuData? cpu = _cpuApi.Get();
        RamData? ram = _ramApi.Get();
        ICollection<ProcessData?> processes = _processApi.Get();

        data = new MainWindowData(cpu, ram, processes);

        this.DataContext = data;
    }
}