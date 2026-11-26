using Monitor.API.Api;
using Monitor.API.Api.DataTransfers;
using System.Windows;

namespace DgMonitor.Frontend;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly ICpuApi _cpuApi = new CpuApi();

    public MainWindow()
    {
        InitializeComponent();

        CpuData? cpu = _cpuApi.Get();

        this.DataContext = cpu;
    }
}