using GreenTrack.Backend.Data;
using GreenTrack.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Prometheus;
using OpenTelemetry;
using OpenTelemetry.Trace;
using OpenTelemetry.Resources;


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

builder.Services.AddOpenTelemetry() 
    .WithTracing(tracerProviderBuilder =>
    {
        tracerProviderBuilder
            .SetResourceBuilder(
                ResourceBuilder.CreateDefault()
                    .AddService("GreenTrack.Backend")
            )
            // Incoming HTTP requests
            .AddAspNetCoreInstrumentation()
            // Outgoing HTTP request
            .AddHttpClientInstrumentation()

            // OTLP Exporter (Honeycomb)
            .AddOtlpExporter(options =>
                {
                    options.Endpoint = new Uri("http://localhost:4318/v1/traces");
                })
            .AddOtlpExporter(options =>
            {
                options.Endpoint = new Uri("https://api.honeycomb.io:443");
                options.Headers = "x-honeycomb-team=HONEYCOMB_API_KEY,x-honeycomb-dataset=greentrack";
            });
    }
    );


var app = builder.Build();

// Swagger visible aussi en production
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "GreenTrack API V1");
    c.RoutePrefix = string.Empty; // Swagger dispo sur http://localhost:5000/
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

