using DotNetCore.CAP;

var builder = Host.CreateApplicationBuilder(args);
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
    options.DefaultGroupName = "notifications";
    options.UseSqlite("Data Source=databases.db");
});
builder.Services.AddSingleton<MessageHandler>();
var host = builder.Build();
host.Run();


public class MessageHandler : ICapSubscribe
{
    [CapSubscribe("test")]
    public async Task Handle(Message message)
    {
        Console.WriteLine($"Received message: {message.Name}");
    }
}

public record Message(string Name);