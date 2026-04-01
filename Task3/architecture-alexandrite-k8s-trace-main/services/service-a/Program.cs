using System.Diagnostics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:8080");

var serviceName = "service-a";
var serviceBUrl = builder.Configuration["SERVICE_B_URL"] ?? "http://service-b:8080";
var otlpEndpoint = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]
    ?? "http://simplest-collector:4317";

var activitySource = new ActivitySource(serviceName);

builder.Services.AddHttpClient();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(serviceName))
    .WithTracing(tracing => tracing
        .AddSource(serviceName)
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri(otlpEndpoint);
            options.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
        }));

var app = builder.Build();

app.MapGet("/", async (IHttpClientFactory httpClientFactory, CancellationToken cancellationToken) =>
{
    using var activity = activitySource.StartActivity("call-service-b");

    var client = httpClientFactory.CreateClient();
    var response = await client.GetStringAsync(serviceBUrl, cancellationToken);

    activity?.SetTag("service_b.url", serviceBUrl);
    activity?.SetTag("service_b.response", response);

    return Results.Text($"service-a -> {response}");
});

app.Run();
