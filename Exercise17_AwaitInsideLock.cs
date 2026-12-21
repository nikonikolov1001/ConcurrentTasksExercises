namespace Exercise17;

class Program
{
    static readonly SemaphoreSlim locker = new SemaphoreSlim(1, 1);
    static int visitors = 0;

    static async Task Main()
    {
        await Task.WhenAll(AddVisitorAsync(), AddVisitorAsync(), AddVisitorAsync());
        Console.WriteLine($"Visitors: {visitors}");
    }

    static async Task AddVisitorAsync()
    {
        await locker.WaitAsync();
        try
        {
            int current = visitors;
            await Task.Delay(100);
            visitors = current + 1;
        }
        finally
        {
            locker.Release();
        }
    }
}
