using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Monitor.API.Api;
using Monitor.API.Api.DataTransfers;

namespace DgMonitor.Frontend;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly ICpuApi _cApi = new CpuApi();
    private uint attempts = 0;
    
    private CpuData? GetCpuData()
    {
        CpuData? data = null;

        if (attempts >= 5)
        {
            return null;
        } 

        while (data == null)
        {
            data = _cApi.Get();
            Thread.Sleep(2000);
            attempts++;
        }

        return data;
    }

    public MainWindow()
    {
        InitializeComponent();

        CpuData? data = GetCpuData();

        if (data == null) return;

        this.DataContext = data;
    }
}