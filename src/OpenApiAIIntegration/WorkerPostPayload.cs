using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.Plugins.OpenApi;
using Microsoft.SemanticKernel.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace OpenApiAIIntegration
{
    public class WorkerPostPayload
    {
        private readonly ILogger<WorkerPostPayload> _logger;
        private readonly Kernel _kernel;
        public WorkerPostPayload(ILogger<WorkerPostPayload> logger, Kernel kernel)
        {
            _logger = logger;
            _kernel = kernel;
        }

        // Suppress the SKEXP0040 diagnostic for evaluation-only APIs
        #pragma warning disable SKEXP0040

        public async Task RunAsync()
        {
            _logger.LogInformation("🚀 Starting Worker with Semantic Kernel + OpenAI...");
            // 1. Initialize a custom HttpClient (useful for ignoring local SSL warnings on localhost)
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            using var httpClient = new HttpClient(handler);

            // 2. Define the exact execution parameters overriding the server URL
            var executionParameters = new OpenApiFunctionExecutionParameters
            {

                ServerUrlValidationOptions = new RestApiOperationServerUrlValidationOptions
                {
                    AllowPrivateNetworkAccess = true,
                    AllowedBaseUrls = new List<Uri> { new Uri("https://localhost:7283") }
                },
                HttpClient = httpClient,
                EnableDynamicPayload = false
            };


            // Import from a public OpenAPI spec
            var plugin = await _kernel.ImportPluginFromOpenApiAsync(
                "weatherforecast",
                new Uri("https://localhost:7283/swagger/v1/swagger.json"),
                executionParameters
               );
            KernelFunction postweatherforecastFunction = plugin["postapiweatherforecasts"];

            // Create the payload for the post weatherforecast Function function.
            string payload = """
            {
            "date": "2026-07-10T05:04:49.547Z",
            "temperatureC": 32,
            "summary": "Today weather is cloudy and humid",
            "locationId": "3234b6ee-d275-4def-be03-acb09eda0fc7"
            }
            """;

            // Create arguments for the post weatherforecast Function 
            KernelArguments arguments = new()
            {
                ["payload"] = payload,
                ["content-type"] = "application/json"
            };

            // Example of how to invoke the post weatherforecast Function  explicitly
            await this._kernel.InvokeAsync(postweatherforecastFunction, arguments);

            // Example of how to have the post weatherforecast Function  invoked by the AI
            OpenAIPromptExecutionSettings settings = new() { FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() };
            await this._kernel.InvokePromptAsync("Create weather forecast for a given location.", new KernelArguments(settings));
        }
    }
}
