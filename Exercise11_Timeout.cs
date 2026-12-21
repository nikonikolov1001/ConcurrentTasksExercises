namespace Exercise11;

class Program
{
    static async Task Main()
    {
        Console.Write("Server delay (ms): ");
        if (!int.TryParse(Console.ReadLine(), out int ms) || ms < 0)
        {
            Console.WriteLine("Enter a non-negative number of milliseconds.");
            return;
        }

        Task<string> answer = AskServerAsync(ms);
        Task timeout = Task.Delay(2000);

        if (await Task.WhenAny(answer, timeout) == timeout)
        {
            Console.WriteLine("Timeout! The server did not answer in 2 seconds.");
        }
        else
        {
            Console.WriteLine($"Answer: {await answer}");
        }
    }

    static async Task<string> AskServerAsync(int ms)
    {
        await Task.Delay(ms);
        return "Hello from the server";
    }
}
