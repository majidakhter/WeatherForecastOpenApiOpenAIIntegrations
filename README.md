
In my previous implementation https://github.com/majidakhter/SoupAIConversationalAgent I have implemented solution by using native function plugins with Semantic Kernel and Google Gemini AI model.
Using native function: Functions written directly in C# (or Python/Java)
For this implementation I will use Rest Services OpenAPI specification plugin with Semantic Kernel and Open AI model.
Using an OpenAPI specification: Import existing REST APIs automatically.making it trivial to give AI agents access to external services:

Before you can use Semantic Kernel OpenAPI plugin integration in C#, you need a few things in place. First and foremost, the REST API you want to integrate must expose 
an OpenAPI specification. This is typically a JSON or YAML file that describes all the endpoints, parameters, request/response schemas, and authentication methods.
Many modern APIs provide this automatically at endpoints like /swagger.json or /openapi.json

 By simply pointing Semantic Kernel at an OpenAPI specification, you can automatically generate kernel functions for every endpoint in that API. 
 Your LLM can then call those endpoints as if they were native functions, all without you writing a single line of glue code. 
 This is transformative for integrating third-party services, internal microservices, or any API that exposes an OpenAPI spec.

 When you import an OpenAPI plugin into Semantic Kernel, the framework reads the OpenAPI specification file and automatically generates KernelFunction instances for each 
 operation defined in that spec. Each HTTP operation (GET, POST, PUT, DELETE, etc.) becomes a function that the AI model can discover and invoke.
OpenAPI plugins can modify the state of the system using POST, PUT, or PATCH operations. These operations often require a payload to be included with the request.
you can refer the swaggeryi which shows the endpoint available in weatherforecast api 
<a href="image/webapifunc.jpg" target="\_blank">
<img src="image/webapifunc.jpg"/>
</a>
Semantic Kernel offers a few options for managing payload handling for OpenAPI plugins, depending on your specific scenario and API requirements.

The WeatherForecast API includes six endpoints: one end point gives all the location and other one get endpoint return weatherforecast by forecastid, third get endpont return
all the weatherforecast apart from these get call we have post put and delete endpoint to which we can post update or delete the data from console apllication using openai model
It also provides the following
Semantic descriptions for the endpoints and their parameters
The types of the parameters
The expected responses

With Semantic Kernel, you can add OpenAPI plugins from various sources, such as a URL, file, or stream. Additionally, plugins can be created once and reused across 
multiple kernel instances or agents.

When you run this code, Semantic Kernel downloads the OpenAPI spec from the URL, parses it, and creates kernel functions for each operation. The plugin name "PetStore" becomes the prefix for all function names, helping you organize multiple plugins in the same kernel.

The output shows below exactly what functions were created. 
<a href="image/consoleai.jpg" target="\_blank">
<img src="image/consoleai.jpg"/>
</a>
For the weatherforecast API, you'll see functions like 
GetApiLocations:
GetApiWeatherforecastsId:
PutApiWeatherforecastsId:
DeleteApiWeatherforecastsId:
GetApiWeatherforecasts:
PostApiWeatherforecasts. 
Each function name corresponds to the operationId field in the OpenAPI spec, and the description comes from the operation's summary or description field.

Once you've imported an OpenAPI plugin, invoking the functions works exactly like invoking native kernel functions. The most powerful pattern is auto-invocation during chat,
where the LLM decides which API calls to make based on the conversation:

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
For More Detail Implementation you refer OpenApiAIIntegration Project WorkerPostPayload.cs class
I have also implemnted WorkerProcess to list all the endpoint available in the weatherforecast api and other class Worker PostResult.cs class which return weatherforecastId
after posting payload to post method

# Sequence Diagram

<a href="image/openaiopenapiintg.jpg" target="\_blank">
<img src="image/openaiopenapiintg.jpg"/>
</a>
# Weather API 

An opinionated **ASP.NET Core** solution setup for creating event driven web applications using **Clean Code Architecture** and **Domain-Driven Design** principles.

The setup follows important modern development principles such as high test coverage, SOLID principles, containerisation, code-first database management, enforced code styles, API tests, architecture tests and automated acceptance testing.

The application extends the typical *Weather Forecast* example provided in default .NET project templates and contains the following components:

- **API** - ASP.NET 8 REST API with Swagger support
- **Database** - SQL Server/PostgreSQL database integration via Entity Framework Core
- **Migrations** - Code-First database migrations managed using a console application
- **Message Bus** - RabbitMQ message bus integrated using [MiniTransit](https://github.com/matt-bentley/MiniTransit)
- **Integration** - Console application worker service for processing events from the message bus
  

## Quick Start

*All of the required tools and libraries must be installed using the **Developer Guide** before these steps can be run.*

1. Start local database in Docker

```bash
docker-compose --profile dev up -d
```

2. Run the **WeatherForecast.Migrations** project to deploy database schema
3. Run the following projects to debug the application
- **WeatherForecast.Api**
- **CleanArchitecture.Integration**
4. Open Command Prompt or Bash then change the path to root directory of project OpenApiAIIntegration. Build the project and then type dotnet run

## Install Template

The solution can be installed as a template to be used for creating new solutions via the .NET ClI or Visual Studio.

```bash
# Install from directory
dotnet new install .

# Uninstall from directory
dotnet new uninstall .
```

# Developer Guide

The following steps are required to get your Developer machine ready for working with this project. 

This project uses NET 8.0. Everything you need to get started should be included below - if there are any gaps, please do add them in.

## IDE

### Visual Studio 2022

Visual Studio 2022 is recommending for opening the main solution for this project - `WeatherForecast.sln`.

### Visual Studio Code


## Solution Project Structure

The solution is broken down into the following projects:

- **WeatherForecast.Api** - ASP.NET 8 Web API with Swagger support
- **WeatherForecast.Application** - Application layer containing Commands/Queries/Domain Event Handlers
- **WeatherForecast.Core** - Domain layer containing Entities and Domain Events
- **WeatherForecast.Infrastructure** - Infrastructure layer for all external integration e.g. database, notifications, serialization
- **WeatherForecast.Integration** - .NET 8 console application worker service for processing events from the message bus
- **WeatherForecast.Web** - Angular 19 SPA hosted using ASP.NET 8
- **WeatherForecast.Hosting** - Hosting cross-cutting concerns e.g. configuration and logging
- **WeatherForecast.Migrations** - Code-First EF database migrations and migration runner
- **OpenApiAIIntegration - Consoleapplication which use semantic kernal and openAI model 

## Microsoft.SemanticKernel

On the Semantic Kernel side, you need the Microsoft.SemanticKernel.Plugins.OpenApi NuGet package

dotnet add package Microsoft.SemanticKernel.Plugins.OpenApi

## Entity Framework Core

Entity Framework Core (EF) is used as the database ORM for this proect.

Install the Entity Framework CLI
```bash
dotnet tool install --global dotnet-ef
```

## Docker

Docker is used to build and deploy the code for this project. It is also used to spin-up services for local development such as the database and RabbitMQ message bus.

### Docker Desktop

Docker Desktop is recommended for running Docker if you are using a Windows development machine.

### Docker Compose

Docker Compose is used to orchestrate running Docker images for local development. This is included as part of Docker Desktop.

## Kubernetes

Kubernetes manifests have been created for deploying the application to Kubernetes if required.


# Architecture and Development Principles

The following principles are used in the code and architecture for this application.

## Clean Code Architecture

Clean Code Architecture is used to split the projects used into the following layers:

- Presentation - API projects
- Application - Application services
- Core - Domain logic and Entities
- Infrastucture - Services for working with external systems e.g. database, event bus

# Migrations

All schema and data migrations are automated using the **CleanArchitecture.Migrations** project.

The migrations are generated from and held in the **CleanArchitecture.Migrations** project. 
Migrations are generated automatically using the EF CLI. Each time the EF CLI is used a migration class will be added to a **Migrations** folder in the project. EF will compare the entities in your EF Context class to the existing snapshot and work out what migrations need to be added.

## Create a Database Migration

A migration can be generated using the following command:

```bash
dotnet ef migrations add <migration-name>
```

Before migrations can be added the database must be running. See 'Run Local Database in Docker'.

## Run Migrations

Migrations can be run by running the **CleanArchitecture.Migrations** console app project.

# Running the Project

Before the project can be run all of the **Developer Setup** steps must be completed.

There are also some additional steps which must be run to setup your local environment.

## Local Environment Setup

The following steps must be performed to setup your local environment for running the project.

### Start Local Instances

Docker is used to start the following services locally:

- SQL Server or PostgreSQL
- RabbitMQ

A **dev** profile is included in the docker-compose file to run the required local services:
```
docker-compose --profile dev up -d
```

The services can be stopped using:

```
docker-compose --profile dev down
```

This will not delete the data volumes created for the database so that the container can be started-up up again with the same data. To delete the data volume the following must be used:

```
docker-compose --profile dev down -v
```

### Setup Database

Once the local database is running in Docker the **CleanArchitecture.Migrations** project (See [Run Migrations]) must be run to instantiate the database and populate some seed data.





