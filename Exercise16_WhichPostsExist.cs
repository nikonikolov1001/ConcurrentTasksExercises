namespace Exercise16;

class Program
{
    static async Task Main()
    {
        int[] ids = { 1, 50, 100, 101, 500 };
        using HttpClient client = new HttpClient();

        List<Task<HttpResponseMessage>> tasks = new List<Task<HttpResponseMessage>>();
        foreach (int id in ids)
        {
            tasks.Add(client.GetAsync("https://jsonplaceholder.typicode.com/posts/" + id));
        }

        int count = 0;
        try
        {
            HttpResponseMessage[] responses = await Task.WhenAll(tasks);
            for (int i = 0; i < ids.Length; i++)
            {
                HttpResponseMessage response = responses[i];
                Console.WriteLine($"Post {ids[i]}: {(int)response.StatusCode}");
                if (response.IsSuccessStatusCode)
                {
                    count++;
                }
            }

            Console.WriteLine($"Found {count} of 5 posts.");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Request failed: {ex.Message}");
        }
        finally
        {
            foreach (Task<HttpResponseMessage> task in tasks)
            {
                if (task.IsCompletedSuccessfully)
                {
                    HttpResponseMessage response = await task;
                    response.Dispose();
                }
            }
        }
    }
}
