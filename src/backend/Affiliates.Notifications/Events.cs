using System.Text.Json.Serialization;
using Paramore.Brighter;
using Paramore.Brighter.JsonConverters;
using Trellis;

namespace Affiliates.Notifications;
public partial class AffiliateId : RequiredGuid<AffiliateId>;

public partial class AffiliateName : RequiredString<AffiliateName>;
public record AffiliateCode 
{
    public static Result<AffiliateCode> TryCreate(string code) => 
        code.ToResult()
            .Ensure(s => !string.IsNullOrWhiteSpace(s), Error.Domain("Affiliate code cannot be null or whitespace"))
            .Map(s => new AffiliateCode(s));
    
    public string Value { get; }
    private AffiliateCode(string value) => Value = value;
}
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
