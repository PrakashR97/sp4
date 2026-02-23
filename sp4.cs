using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        string accessToken = "YOUR_ACCESS_TOKEN";

        string url = "https://inspirewellness.sharepoint.com/sites/FRNewConcepts/_api/web/lists/GetByTitle('FR New Concept Request')/items";

        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            HttpResponseMessage response = await client.GetAsync(url);

            string result = await response.Content.ReadAsStringAsync();
            Console.WriteLine(result);
        }
    }
}
