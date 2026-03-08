using System.Text.Json.Serialization;
using Affiliates.Api;
using Paramore.Brighter;
using Paramore.Brighter.Extensions.DependencyInjection;
using Paramore.Brighter.JsonConverters;
using Paramore.Brighter.MessagingGateway.RMQ.Async;
using Paramore.Brighter.ServiceActivator.Extensions.DependencyInjection;
using Trellis;
using Trellis.Asp;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddRabbitMQClient("rabbit");
var rmqConnection = new RmqMessagingGatewayConnection
{
    AmpqUri = new AmqpUriSpecification(new Uri(builder.Configuration.GetConnectionString("rabbit"))),
    Exchange = new Exchange("affiliates")
};
builder.Services.AddBrighter(options =>
{
    options.HandlerLifetime = ServiceLifetime.Scoped;
})
.AddProducers(configuration =>
{
    configuration.ProducerRegistry = new RmqProducerRegistryFactory(rmqConnection,
        [
            new RmqPublication
            {
                Topic = new RoutingKey(nameof(AffiliateCreated)),
                RequestType = typeof(AffiliateCreated),
                WaitForConfirmsTimeOutInMilliseconds = 1000,
                MakeChannels = OnMissingChannel.Create
            }
        ]).Create();
}).AutoFromAssemblies([ typeof(AffiliateCreated).Assembly]);

builder.Services.AddConsumers(options =>
{
    options.DefaultChannelFactory = new ChannelFactory(new RmqMessageConsumerFactory(rmqConnection));
    options.Subscriptions =
    [
        new RmqSubscription<AffiliateCreated>(
            subscriptionName: new SubscriptionName("AffiliateCreatedConsumer"),
            channelName: new ChannelName("AffiliateCreatedChannel"),
            routingKey: new RoutingKey(nameof(AffiliateCreated)),
            messagePumpType: MessagePumpType.Proactor,
            timeOut: TimeSpan.FromMilliseconds(200),
            isDurable: true,
            makeChannels: OnMissingChannel.Create)
    ];
}).AutoFromAssemblies();

var app = builder.Build();

app.MapGet("/", (IAmACommandProcessor commandProcessor) => 
    Affiliate.TryCreate(AffiliateName.Create("John Doe"), AffiliateCode.TryCreate("A3324").Value)
        .TapAsync(a => commandProcessor.SendAsync(
            new AffiliateCreated(a.Name, a.Code, DateTime.UtcNow)
            {
                Id = Id.Random()
            }))
        .ToHttpResultAsync());

var affiliatesGroup = app.MapGroup("/affiliates");
affiliatesGroup.MapGet("/register", () =>
{
    
});

app.Run();

public class AffiliateCreatedHandler(ILogger<AffiliateCreatedHandler> logger) : RequestHandlerAsync<AffiliateCreated>
{
    public override Task<AffiliateCreated> HandleAsync(AffiliateCreated command, CancellationToken cancellationToken = new CancellationToken())
    {
        logger.LogInformation("Affiliate created: {Name} ({Code})", command.Name, command.Code);
        return Task.FromResult(command);
    }
}
