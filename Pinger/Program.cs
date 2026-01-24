using PingerCore;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace Pinger;

public class Program
{
    public static void Main(string[] args)
    {
        var executableDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var configFile = Path.Combine(executableDirectory!, "pingConfig.json");
        if (!File.Exists(configFile))
        {
            Console.WriteLine("Please create the pingConfig.json file");
            Environment.Exit(1);
        }

        PingConfig? config = null;
        try
        {
            var text = File.ReadAllText(configFile);
            config = JsonSerializer.Deserialize<PingConfig>(text, new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (Exception)
        {
            Console.WriteLine("Unable to read the pingConfig.json file");
            Environment.Exit(2);
        }

        if (config == null)
        {
            Console.WriteLine("Unable to read the pingConfig.json file");
            Environment.Exit(2);
        }

        if (config.Entries.Length == 0)
        {
            Console.WriteLine("Please add some entries to the config");
            Environment.Exit(2);
        }

        var groups = new PingGroup(config);
        var recorder = new Recorder(config.LogFile);
        var display = false;
        var keepPinging = true;
        while (keepPinging)
        {
            var result = groups.Ping();
            
            var times = new StringBuilder(DateTime.Now.ToString("G")+" - ");
            for (var index = 0; index < result.Times.Length; index++)
            {
                times.AppendFormat($"{result.Times[index]}{(result.InError[index] ? "!" : "")} ".PadRight(5));
                times.AppendFormat($"({result.Averages[index]}) ".PadRight(5));
            }
            
            var hasError = result.InError.Length == result.InError.Count(x => x);
            if (hasError) 
                recorder.Write(times.ToString());
            if (hasError || display) 
                Console.WriteLine(times);
            
            Thread.Sleep(1000);
            
            if (Console.KeyAvailable)
            {
                var info = Console.ReadKey(true);
                switch (info.Key)
                {
                    case ConsoleKey.H:
                    {
                        Console.WriteLine("H - Help");
                        Console.WriteLine("I - Info on targets");
                        Console.WriteLine("S or Space - Toggle show results");
                        Console.WriteLine("Q - Quit");
                        Console.WriteLine();
                        break;
                    }
                    case ConsoleKey.I:
                        Console.WriteLine(string.Join("     ", groups.Targets.Select(x => x.Address)));
                        break;
                    case ConsoleKey.Q:
                        keepPinging = false;
                        break;
                    case ConsoleKey.S or ConsoleKey.Spacebar:
                        display = !display;
                        break;
                }
            }
        }
    }
}