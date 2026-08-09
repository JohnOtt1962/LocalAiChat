using LocalAi.Client.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AI_Harness.Network
{
    internal class AI_Network
    {
        private static readonly HttpClient client = new HttpClient();
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly string _apiKey;
        private readonly string _url;
        private readonly ChatRequest _request;

        public AI_Network(string apiKey, string url, ChatRequest request)
        {
            _apiKey = apiKey;
            _url = url;
            _request = request;
        }

        public async Task<ChatCompletionResponse?> GetAiClientAsync()
        {
            ChatCompletionResponse? responseRecord;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            string jsonPayload = JsonSerializer.Serialize(_request);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync(_url, content);
            string responseString = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode && !string.IsNullOrEmpty(responseString))
            {
                responseRecord = JsonSerializer.Deserialize<ChatCompletionResponse>(responseString);
            }
            else
            {
                responseRecord = null;
            }

            return responseRecord;
        }
    }
}