using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.WriteLine("Smart Wi-Fi Switcher started...");

        // CHANGE THESE TO YOUR REAL WIFI NAMES
        string wifi1 = "Ron 5G";
        string wifi2 = "Ron 2.4G";

        ConnectToWifi(wifi1);
        Thread.Sleep(5000); // wait 5 seconds

        ConnectToWifi(wifi2);

        Console.WriteLine("Done. Press any key to exit.");
        Console.ReadKey();
    }

    static void ConnectToWifi(string wifiName)
    {
        Console.WriteLine($"Connecting to {wifiName}...");

        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = "netsh",
            Arguments = $"wlan connect name=\"{wifiName}\"",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        Process process = Process.Start(psi);
        process.WaitForExit();

        Console.WriteLine($"Switched to {wifiName}");
    }
}
