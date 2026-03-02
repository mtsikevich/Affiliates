using DotNetCore.CAP;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddRabbitMQClient("rabbit");
builder.Services.AddCap(options =>
{
    options.UseRabbitMQ(mqOptions =>
    {
        var uri = new Uri(builder.Configuration.GetConnectionString("rabbit"));

        mqOptions.HostName = uri.Host;
        mqOptions.Port = uri.Port;
        mqOptions.UserName = builder.Configuration.GetSection("RABBIT_USERNAME").Get<string>();
        mqOptions.Password = builder.Configuration.GetSection("RABBIT_PASSWORD").Get<string>(); 
        
        mqOptions.ExchangeName = "affiliates-exchange";
    });
    options.DefaultGroupName = "producer";
    options.UseSqlite("Data Source=database.db");
});

var app = builder.Build();

app.MapGet("/", async (ICapPublisher capPublisher) =>
{
    await capPublisher.PublishAsync("test", new Message("test message"));
});

app.Run();

public record Message(string Name);