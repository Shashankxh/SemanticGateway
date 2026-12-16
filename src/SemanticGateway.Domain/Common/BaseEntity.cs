using System;
using System.Collections.Generic;
using System.Text;

namespace SemanticGateway.Domain.Common
{
   public abstract class BaseEntity : IAuditedEntity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        public DateTime CreatedAtUtc { get; protected set; } = DateTime.UtcNow;
        public string? CreatedBy { get; protected set; }
        public DateTime? UpdatedAtUtc { get; protected set; }
        public string? UpdatedBy { get; protected set; }

        public void SetAuditCreated(string? createdBy, DateTime? timestamp = null)
        {
            CreatedBy = createdBy;
            CreatedAtUtc = timestamp ?? DateTime.UtcNow;
        }

        public void SetAuditUpdated(string? updatedBy, DateTime? timestamp = null)
        {
            UpdatedBy = updatedBy;
            UpdatedAtUtc = timestamp ?? DateTime.UtcNow;
        }
    }
}
