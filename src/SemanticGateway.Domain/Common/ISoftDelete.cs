using System;
using System.Collections.Generic;
using System.Text;

namespace SemanticGateway.Domain.Common
{
    public interface ISoftDelete
    {
        bool IsDeleted { get; }
        DateTime? DeletedAtUtc { get; }
        void MarkDeleted();
        void UndoDelete();
    }
}
