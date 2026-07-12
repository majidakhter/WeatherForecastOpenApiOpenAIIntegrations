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
    public class WorkerProcess
    {
        private readonly ILogger<WorkerProcess> _logger;
        private readonly Kernel _kernel;

        private readonly ChatHistory history;
        public WorkerProcess(ILogger<WorkerProcess> logger, Kernel kernel, ChatHistory chatHistory)
        {
            _logger = logger;
            _kernel = kernel;
            this.history = chatHistory;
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
           
             
            var chatService = _kernel.GetRequiredService<IChatCompletionService>();

            // Import from a public OpenAPI spec
            var plugin = await _kernel.ImportPluginFromOpenApiAsync(
                "weatherforecast",
                new Uri("https://localhost:7283/swagger/v1/swagger.json"),
                executionParameters
               );
            // From a local file
            //var inventoryPlugin = await kernel.ImportPluginFromOpenApiAsync(
            // "Inventory",
            // new FileInfo("./openapi/inventory-api.yaml"),
            // new OpenApiFunctionExecutionParameters
            // {
            // HttpClient = httpClient,
            //ServerUrlOverride = new Uri("https://api.internal.company.com"),
            //IgnoreNonCompliantErrors = true
            // });

            Console.WriteLine($"Imported {plugin.Count()} functions from OpenAPI spec");
            foreach (var function in plugin)
            {
                Console.WriteLine($"  {function.Name}: {function.Description}");
            }
            //automatic function invocation based on natural language input.
            var settings = new OpenAIPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
            };
            
            var history = new ChatHistory();
            history.AddUserMessage("Find a weather of particular location using the waetherforecast");

            var response = await chatService.GetChatMessageContentAsync (history, settings, _kernel);
            Console.WriteLine(response.Content);
           
            //Console.WriteLine(await _kernel.InvokePromptAsync("List all of the forecast .", new(settings)));
        }
    }
}
