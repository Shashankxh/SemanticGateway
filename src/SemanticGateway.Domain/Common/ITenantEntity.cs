using System;
using System.Collections.Generic;
using System.Text;

namespace SemanticGateway.Domain.Common
{
    public interface ITenantEntity
    {
        public Guid TenantId { get; }
    }
}
