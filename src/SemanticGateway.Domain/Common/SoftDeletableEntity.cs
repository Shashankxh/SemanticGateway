using System;
using System.Collections.Generic;
using System.Text;

namespace SemanticGateway.Domain.Common
{
    public abstract class SoftDeletableEntity: BaseEntity, ISoftDelete
    {
        public bool IsDeleted { get; protected set; }
        public DateTime? DeletedAtUtc { get; protected set; }

        public virtual void MarkDeleted()
        {
            IsDeleted = true;
            DeletedAtUtc = DateTime.UtcNow;
            SetAuditUpdated(null);
        }

        public virtual void UndoDelete()
        {
            IsDeleted = false;
            DeletedAtUtc = null;
            SetAuditUpdated(null);
        }
    }
}
