using SemanticGateway.Domain.Common;

namespace SemanticGateway.Domain.Entities;

public class Tenant : SoftDeletableEntity
{
    //Name, ApiKeyHash, MonthlyTokenQuota, IsActive
    public string Name { get; private set; } = string.Empty;
    public string ApiKeyHash { get; private set; } = string.Empty;
    public int MonthlyTokenQuota { get; private set; }
    public bool IsActive { get; private set; }
}
