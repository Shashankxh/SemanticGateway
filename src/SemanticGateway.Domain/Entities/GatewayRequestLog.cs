using SemanticGateway.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SemanticGateway.Domain.Entities
{
    public class GatewayRequestLog : BaseEntity
    {
        //immutable fields, decimal EstimatedCostUsd, ProviderUsed, LatencyMs, Status, PromptHash, CacheHit, SimilarityScore, constructor guards

        public GatewayRequestLog(string promptHash, string providerUsed, decimal estimatedCostUsd, int latencyMs, string status, bool cacheHit, double similarityScore)
        {
            if (string.IsNullOrWhiteSpace(promptHash))
                throw new ArgumentException("Prompt hash cannot be empty.", nameof(promptHash));
            if (string.IsNullOrWhiteSpace(providerUsed))
                throw new ArgumentException("Provider used cannot be empty.", nameof(providerUsed));
            if (estimatedCostUsd < 0)
                throw new ArgumentOutOfRangeException(nameof(estimatedCostUsd), "Estimated cost cannot be negative.");
            if (latencyMs < 0)
                throw new ArgumentOutOfRangeException(nameof(latencyMs), "Latency cannot be negative.");
            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException("Status cannot be empty.", nameof(status));
            if (similarityScore < 0 || similarityScore > 1)
                throw new ArgumentOutOfRangeException(nameof(similarityScore), "Similarity score must be between 0 and 1.");
            PromptHash = promptHash;
            ProviderUsed = providerUsed;
            EstimatedCostUsd = estimatedCostUsd;
            LatencyMs = latencyMs;
            Status = status;
            CacheHit = cacheHit;
            SimilarityScore = similarityScore;
        }

        public string PromptHash { get; private set; }
        public string ProviderUsed { get; private set; }
        public decimal EstimatedCostUsd { get; private set; }
        public int LatencyMs { get; private set; }
        public string Status { get; private set; }
        public bool CacheHit { get; private set; }
        public double SimilarityScore { get; private set; }
        public Guid TenantId { get; private set; }
        public Tenant Tenant { get; private set; }
        public void AssociateWithTenant(Tenant tenant)
        {
            if (tenant == null)
                throw new ArgumentNullException(nameof(tenant), "Tenant cannot be null.");
            Tenant = tenant;
            TenantId = tenant.Id;
        }
        public void UpdateStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                throw new ArgumentException("New status cannot be empty.", nameof(newStatus));
            Status = newStatus;
            SetAuditUpdated(null);
        }
        public void UpdateEstimatedCost(decimal newEstimatedCost)
        {
            if (newEstimatedCost < 0)
                throw new ArgumentOutOfRangeException(nameof(newEstimatedCost), "Estimated cost cannot be negative.");
            EstimatedCostUsd = newEstimatedCost;
            SetAuditUpdated(null);
        }
    }
}
