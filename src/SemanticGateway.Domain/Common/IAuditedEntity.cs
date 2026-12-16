using System;
using System.Collections.Generic;
using System.Text;

namespace SemanticGateway.Domain.Common
{
    public interface IAuditedEntity
    {
        DateTime CreatedAtUtc { get; }
        string? CreatedBy { get; }
        DateTime? UpdatedAtUtc { get; }
        string? UpdatedBy { get; }
        void SetAuditCreated(string? createdBy, DateTime? timestamp = null);
        void SetAuditUpdated(string? updatedBy, DateTime? timestamp = null);
    }
}
