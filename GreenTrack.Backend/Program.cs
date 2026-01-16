using GreenTrack.Backend.Data;
using GreenTrack.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Prometheus;
using OpenTelemetry;
using OpenTelemetry.Trace;
using OpenTelemetry.Resources;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
// X-Ray disabled to avoid AWS charges
// using Amazon.XRay.Recorder.Core;
// using Amazon.XRay.Recorder.Handlers.AspNetCore;


//"GreenTrackDb": " Host=localhost;Port=5432;Database=greentrack;Username=postgres;Password=kha9lil.BKBG@"


var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://+:5000");

// Add services
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
/*
builder.Services.AddDbContext<GreenTrackContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("GreenTrackDb")));*/

builder.Services.AddDbContextFactory<GreenTrackContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("GreenTrackDb"))
           .EnableSensitiveDataLogging()
           .LogTo(Console.WriteLine, LogLevel.Information));

builder.Services.AddHttpClient<PrometheusService>();



builder.Services.AddScoped<PipelineService>();


// Configure Otel
builder.Services.AddOpenTelemetry().WithTracing(builder => builder
    .AddAspNetCoreInstrumentation()
    .AddHttpClientInstrumentation()
    .AddSource("GreenTrack")
    .AddOtlpExporter());

// X-Ray disabled to avoid AWS charges
// bool xrayEnabled = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AWS_ACCESS_KEY_ID"));
// if (xrayEnabled)
// {
//     Console.WriteLine("✅ AWS credentials found - X-Ray tracing enabled");
//     AWSXRayRecorder.InitializeInstance();
// }
// else
// {
//     Console.WriteLine("⚠️ AWS credentials not found - X-Ray tracing disabled");
// }
bool xrayEnabled = false;
Console.WriteLine("ℹ️ X-Ray tracing disabled to avoid AWS charges");




var app = builder.Build();

// Swagger visible aussi en production
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "GreenTrack API V1");
    c.RoutePrefix = string.Empty; // Swagger dispo
    //  sur http://localhost:5000/
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GreenTrackContext>();
    try
    {
        db.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Migration skipped: {ex.Message}");
    }
}

// X-Ray middleware MUST be early (only if enabled)
if (xrayEnabled)
{
    app.UseXRay("GreenTrack.Backend");
}

// app.UseHttpsRedirection();

app.UseRouting();

// Prometheus
app.UseHttpMetrics(); // ajoute des métriques HTTP auto
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();
app.MapMetrics("/metrics"); // endpoint Prometheus

app.MapGet("/", () => "GreenTrack tracing enabled");

app.Run();

