using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.Http;
using Microsoft.SemanticKernel.Plugins.OpenApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OpenApiAIIntegration
{
    public class WorkerPostResult
    {
        private readonly ILogger<WorkerPostResult> _logger;
        private readonly Kernel _kernel;

        public WorkerPostResult(ILogger<WorkerPostResult> logger, Kernel kernel)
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

            //using var httpClient = new HttpClient(new FuncHttpMessageHandler(InterceptRequestAndCustomizeResponseAsync));
            using var httpClient = new HttpClient(handler);

            // 2. Define the exact execution parameters overriding the server URL
            var executionParameters = new OpenApiFunctionExecutionParameters
            {

                ServerUrlValidationOptions = new RestApiOperationServerUrlValidationOptions
                {
                    AllowPrivateNetworkAccess = true,
                    AllowedBaseUrls = new List<Uri> { new Uri("https://localhost:7283") }
                },
                RestApiOperationResponseFactory = IncludeHeadersIntoRestApiOperationResponseAsync,
                HttpClient = httpClient,
                EnableDynamicPayload = false
            };

            // Import from a public OpenAPI spec
           
            var plugin = await OpenApiKernelPluginFactory.CreateFromOpenApiAsync(
                "weatherforecast",
                 new Uri("https://localhost:7283/swagger/v1/swagger.json"),
                executionParameters
                );

            // Create the payload for the createEvent function.
            string payload = """
            {
            "date": "2026-07-10T05:08:49.547Z",
            "temperatureC": 38,
            "summary": "Today weather is dry and hot",
            "locationId": "207c4622-c38f-42ba-b80e-4d28aec552b8"
            }
            """;

            // Create arguments for the createEvent function
            KernelArguments arguments = new()
            {
                ["payload"] = payload,
                ["content-type"] = "application/json"
            };
            FunctionResult createResult = await plugin["postapiweatherforecasts"].InvokeAsync(_kernel, arguments);
            // Get operation response that was modified
            RestApiOperationResponse response = createResult.GetValue<RestApiOperationResponse>()!;

            // Display the 'id'  value
            Console.WriteLine(response);
           
        }

        /// <summary>
        /// A custom factory to transform the operation response.
        /// </summary>
        /// <param name="context">The context for the <see cref="RestApiOperationResponseFactory"/>.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The transformed operation response.</returns>
        private static async Task<RestApiOperationResponse> IncludeHeadersIntoRestApiOperationResponseAsync(RestApiOperationResponseFactoryContext context, CancellationToken cancellationToken)
        {
            // Create the response using the internal factory
            RestApiOperationResponse response = await context.InternalFactory(context, cancellationToken);

            // Obtain the 'id' header value from the HTTP response and include it in the operation response only for the 'postapiweatherforecasts' operation
            if (context.Operation.Id == "postapiweatherforecasts" && context.Response.Headers.TryGetValues("id", out IEnumerable<string>? values))
            {
                response.Headers ??= new Dictionary<string, IEnumerable<string>>();
                response.Headers["id"] = values;
            }

            // Include the request options in the operation response
            if (context.Request.Options is not null)
            {
                response.Data ??= new Dictionary<string, object?>();
                response.Data["http.request.options"] = context.Request.Options;
            }

            // Return the modified response that will be returned to the caller
            return response;
        }

        /// <summary>
        /// A custom HTTP handler to intercept HTTP requests and return custom responses.
        /// </summary>
        /// <param name="request">The original HTTP request.</param>
        /// <returns>The custom HTTP response.</returns>
        private static async Task<HttpResponseMessage> InterceptRequestAndCustomizeResponseAsync(HttpRequestMessage request)
        {
            // Return a mock response that includes the id' header for the 'postapiweatherforecasts' operation
            if (request.RequestUri!.AbsolutePath == "/forecast" && request.Method == HttpMethod.Post)
            {
                return new HttpResponseMessage(HttpStatusCode.Created)
                {
                    Content = new StringContent("Success", Encoding.UTF8, "application/json"),
                    Headers =
                {
                    { "id", "12345" }
                }
                };
            }

            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }

       /* public class FuncHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> _handlerFunc;

            public FuncHttpMessageHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> handlerFunc)
            {
                _handlerFunc = handlerFunc ?? throw new ArgumentNullException(nameof(handlerFunc));
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return _handlerFunc(request);
            }

        }*/
    }
}
