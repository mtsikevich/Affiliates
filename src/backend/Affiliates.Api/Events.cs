using System.Text.Json.Serialization;
using Paramore.Brighter;
using Paramore.Brighter.JsonConverters;
using Trellis;

namespace Affiliates.Api;

public record AffiliateCreated(
    AffiliateName Name,
    AffiliateCode Code,
    DateTime OccurredAt) : IRequest, IDomainEvent
{
    [JsonConverter(typeof(IdConverter))]
    public Id? CorrelationId { get; set; }

    [JsonConverter(typeof(IdConverter))]
    public required Id Id { get; set; }
}
