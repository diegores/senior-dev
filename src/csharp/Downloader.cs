using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Threading.Tasks;

public class Downloader
{
    private static readonly ConcurrentBag<string> cache = new ConcurrentBag<string>();
    private static readonly HttpClient httpClient = new HttpClient();

    public static async Task Main(string[] args)
    {
        var tasks = new Task[10];

        for (int i = 0; i < 10; i++)
        {
            string url = $"https://example.com/data/{i}";
            tasks[i] = DownloadAsync(url);
        }

        await Task.WhenAll(tasks);

        Console.WriteLine("Downloads completed");
        Console.WriteLine("Cache size: " + cache.Count);
    }

    private static async Task DownloadAsync(string url)
    {
        try
        {
            var data = await httpClient.GetStringAsync(url);
            cache.Add(data);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error downloading {url}: {ex.Message}");
        }
    }
}
