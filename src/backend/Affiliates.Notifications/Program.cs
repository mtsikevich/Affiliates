using Affiliates.Notifications;
using Paramore.Brighter;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.AddRabbitMQClient("rabbit");
var host = builder.Build();
host.Run();


public class AffiliateCreatedHandler(ILogger<AffiliateCreatedHandler> logger) : RequestHandlerAsync<AffiliateCreated>
{
    public override Task<AffiliateCreated> HandleAsync(AffiliateCreated command, CancellationToken cancellationToken = new CancellationToken())
    {
        logger.LogInformation("Affiliate created: {Name} ({Code})", command.Name, command.Code);
        return Task.FromResult(command);
    }
}