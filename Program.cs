
using KafkaFlow;
using KafkaFlow.Serializer;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using RestKafka.Services;

var builder = WebApplication.CreateBuilder();


const string topicName = "my-topic";
const string producerName = "my-producer";

builder.Services.AddKafka(
    kafka => kafka
        .UseMicrosoftLog()
        .AddCluster(cluster => cluster
            .WithBrokers(new[] { "localhost:9092" })
            .CreateTopicIfNotExists(topicName, 1, 1)
            .AddProducer(
                producerName,
                producer => producer
                    .DefaultTopic(topicName)
                    .AddMiddlewares(m => m.AddSerializer<JsonCoreSerializer>())
            )
        )
);

builder.Services.AddScoped<IKafkaProducerService, KafkaProducerService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi(); // Adds only openapi spec at /openapi/v1.json. No swagger ui
builder.Logging.AddConsole();


var app = builder.Build();
app.UseStatusCodePagesWithReExecute("/error/{0}");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Adds openapi spec at /swagger/v1/swagger.json
    app.UseSwaggerUI(); // Adds swagger ui at /swagger
    // Adds only openapi spec at /openapi/v1.json. No swagger ui.
    // Need to add Swashbuckle.AspNetCore.SwaggerUI or another UI gen tool and point it to /openapi/v1.json
    app.MapOpenApi(); 
}

app.MapControllers();
var logger = app.Services.GetRequiredService<ILogger<Program>>();

app.Lifetime.ApplicationStarted.Register(() =>
{
    var server = app.Services.GetService<IServer>();
    var serverAddressesFeature = server?.Features.Get<IServerAddressesFeature>();
    var addresses = serverAddressesFeature?.Addresses ?? Array.Empty<string>();
    foreach (var address in addresses)
    {
        logger.LogInformation("Now listening on: {Address}", address);
    }
});

app.Run();
 