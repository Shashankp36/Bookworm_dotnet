using Steeltoe.Common.Discovery;
using System.Net.Http.Json;
using Steeltoe.Common.Discovery;
using Steeltoe.Discovery;
using System.Net.Http.Json;


namespace Bookworm.Services
{
    public class MailRequest
    {
        public string To { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
    }
    public class EmailServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly IDiscoveryClient _discoveryClient;

        public EmailServiceClient(HttpClient httpClient, IDiscoveryClient discoveryClient)
        {
            _httpClient = httpClient;
            _discoveryClient = discoveryClient;
        }

        public async Task SendEmailAsync(MailRequest mailRequest)
        {
         


            var baseUrl = "http://localhost:8082/api/email/send"; // instance.Uri already includes port (8082)

            var response = await _httpClient.PostAsJsonAsync(baseUrl, mailRequest);

            response.EnsureSuccessStatusCode();
        }
    }

}
