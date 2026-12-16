using SemanticGateway.Domain.Common;

namespace SemanticGateway.Domain.Entities;

public class Tenant : SoftDeletableEntity
{
    public Tenant()
    {
        
    }
    //Name, ApiKeyHash, MonthlyTokenQuota, IsActive, KeyPrefix,RequestsPerMinuteLimit 

    //enforce invariants in constructor/factory, and add behavior methods(Deactivate(), UpdateQuota(...), RotateApiKey(...)).

    public string Name { get; private set; } = string.Empty;
    public string ApiKeyHash { get; private set; } = string.Empty;
    public long MonthlyTokenQuota { get; private set; }
    public bool IsActive { get; private set; }
    public string KeyPrefix { get; private set; } = string.Empty;
    public int RequestsPerMinuteLimit { get; private set; }
    public void Deactivate()
    {
        IsActive = false;
    }
    public void UpdateQuota(long newQuota)
    {
        if (newQuota < 0)
        {
            throw new ArgumentException("Quota cannot be negative.");
        }
        MonthlyTokenQuota = newQuota;
    }
    public void RotateApiKey(string newApiKeyHash)
    {
        if (string.IsNullOrWhiteSpace(newApiKeyHash))
        {
            throw new ArgumentException("API key hash cannot be empty.");
        }
        ApiKeyHash = newApiKeyHash;
    }
}
