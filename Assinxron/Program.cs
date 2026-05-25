namespace IThubWebDownload
{
    class Program
    {
        static readonly HttpClient client = new HttpClient();

        static async Task<int> DownloadAndCountSymbols(string url)
        {
            string text = await client.GetStringAsync(url);
            int count = 0;

            for (int i = 0; i < text.Length; i++)
            {
                if (!char.IsWhiteSpace(text[i]))
                {
                    count++;
                }
            }

            Console.WriteLine(url + " скачался");
            return count;
        }

        static async Task Main(string[] args)
        {
            List<Task<int>> tasks = new List<Task<int>>();

            tasks.Add(DownloadAndCountSymbols("https://google.com"));
            tasks.Add(DownloadAndCountSymbols("https://github.com"));
            tasks.Add(DownloadAndCountSymbols("https://microsoft.com"));

            Console.WriteLine("Загрузка");

            int[] results = await Task.WhenAll(tasks);

            Console.WriteLine("Гугл: " + results[0]);
            Console.WriteLine("Гитхаб: " + results[1]);
            Console.WriteLine("Майкрософт: " + results[2]);

            Console.ReadKey();
        }
    }
}
