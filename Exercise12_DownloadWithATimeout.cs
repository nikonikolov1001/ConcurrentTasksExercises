namespace Exercise12;

class Program
{
    static async Task Main()
    {
        Console.Write("Timeout (ms): ");
        if (!int.TryParse(Console.ReadLine(), out int ms) || ms < 0)
        {
            Console.WriteLine("Enter a non-negative number of milliseconds.");
            return;
        }

        using HttpClient client = new HttpClient();
        using CancellationTokenSource cancellation = new CancellationTokenSource();
        const string url = "https://jsonplaceholder.typicode.com/photos";
        Task<string> download = client.GetStringAsync(url, cancellation.Token);
        Task timeout = Task.Delay(ms);

        try
        {
            if (await Task.WhenAny(download, timeout) == timeout)
            {
                Console.WriteLine($"Timeout! No answer in {ms} ms.");
                cancellation.Cancel();
                await download;
            }
            else
            {
                await download;
                Console.WriteLine("Download finished in time.");
            }
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // The download was cancelled because the delay finished first.
        }
        catch (HttpRequestException ex) when (!cancellation.IsCancellationRequested)
        {
            Console.WriteLine($"Download failed: {ex.Message}");
        }
        catch (HttpRequestException) when (cancellation.IsCancellationRequested)
        {
            // The download failed after the timeout was already reported.
        }
    }
}
