namespace Exercise20;

class Program
{
    static readonly string logPath = Path.Combine(AppContext.BaseDirectory, "log.txt");
    static readonly SemaphoreSlim logGate = new SemaphoreSlim(1, 1);

    static async Task Main()
    {
        await File.WriteAllTextAsync(logPath, "");

        await Task.WhenAll(WorkAsync(1), WorkAsync(2), WorkAsync(3), WorkAsync(4), WorkAsync(5));

        string[] lines = await File.ReadAllLinesAsync(logPath);
        Console.WriteLine($"Lines in log: {lines.Length}");
    }

    static async Task WorkAsync(int id)
    {
        await Task.Delay(500);

        await logGate.WaitAsync();
        try
        {
            await File.AppendAllTextAsync(logPath, $"Task {id} finished" + Environment.NewLine);
        }
        finally
        {
            logGate.Release();
        }
    }
}
