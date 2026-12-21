using System.Diagnostics;

namespace Exercise04;

class Program
{
    static async Task Main()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        Task<int> firstRoll = RollDiceAsync();
        Task<int> secondRoll = RollDiceAsync();
        Task<int> thirdRoll = RollDiceAsync();
        int[] rolls = await Task.WhenAll(firstRoll, secondRoll, thirdRoll);

        int total = 0;
        for (int i = 0; i < rolls.Length; i++)
        {
            Console.WriteLine($"Player {i + 1}: {rolls[i]}");
            total += rolls[i];
        }

        stopwatch.Stop();
        Console.WriteLine($"Total: {total}");
        Console.WriteLine($"Took {stopwatch.Elapsed.TotalSeconds:F1} seconds");
    }

    static async Task<int> RollDiceAsync()
    {
        await Task.Delay(1000);
        return Random.Shared.Next(1, 7);
    }
}
