using Trellis;

namespace Affiliates.Api;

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

public class Affiliate : Aggregate<AffiliateId>
{
    public AffiliateName Name { get; }
    public AffiliateCode Code { get; }
    private Affiliate(AffiliateName name, AffiliateCode code): base(AffiliateId.NewUniqueV7())
    {
        Name = name;
        Code = code;
        
        DomainEvents.Add(new AffiliateCreated(name, code, DateTime.UtcNow)
        {
            Id = Paramore.Brighter.Id.Random()
        });
    }

    public static Result<Affiliate> TryCreate(AffiliateName name, AffiliateCode code) =>
        Result.Try(() => new Affiliate(name, code));
}