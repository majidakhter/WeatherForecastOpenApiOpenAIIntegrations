using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Plugins.OpenApi;
using OpenApiAIIntegration;


var builderHosting = Host.CreateApplicationBuilder();

// 1. Obtain the configuration interface (already injected by the builder))
var configuration = builderHosting.Configuration;

// 2. Read the values ​​from the "GeminiConfiguration" section."
var modelId = configuration["OpenAIConfiguration:ModelId"];
var apiKey = configuration["OpenAIConfiguration:ApiKey"];

// 3. Basic verification (optional but recommended)
if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(modelId))
{
    Console.WriteLine("Error: The API Key or Model ID is not configured in appsettings.json.");
    return; // Terminates the application if credentials are missing.
}

// Logging configuration
builderHosting.Logging.ClearProviders();
builderHosting.Logging.AddConsole();
builderHosting.Logging.AddDebug();
builderHosting.Logging.SetMinimumLevel(LogLevel.Trace);

builderHosting.Services.AddScoped(sp => new ChatHistory());

builderHosting.Services.AddTransient(sp => new Kernel(sp));
builderHosting.Services.AddOpenAIChatCompletion(modelId, apiKey);
//builderHosting.Services.AddOpenAIChatClient(modelId, apiKey);

// Register the worker that will use the Kernel and Logger.
//builderHosting.Services.AddTransient<WorkerPostPayload>();
//builderHosting.Services.AddTransient<WorkerPostResult>();
builderHosting.Services.AddTransient<WorkerProcess>();

var host = builderHosting.Build();
//var worker = host.Services.GetRequiredService<WorkerPostResult>();
//var worker = host.Services.GetRequiredService<WorkerPostPayload>();
var worker = host.Services.GetRequiredService<WorkerProcess>();
await worker.RunAsync();