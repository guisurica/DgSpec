using System.Management;

namespace Monitor.API.Core.SystemQueries;

internal static class RootQuery
{
    public static string Root => "root\\CIMV2";

    public static ManagementObjectSearcher CallSearcher(string query)
    {
        return new ManagementObjectSearcher(
            Root,
            query,
            new System.Management.EnumerationOptions(
            null, System.TimeSpan.MaxValue,
            1, true, false, true,
            true, false, true, true));
    }

    public static void CloseSearcher(ManagementObjectSearcher searcher)
    {
        searcher.Dispose();
    }
}