using System;

namespace SupermarketMDIApp.DTO
{
    public class RevenueReportDTO
    {
        public string TransactionId { get; set; }
        public DateTime Timestamp { get; set; }
        public string BranchName { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public string SyncSource { get; set; }
    }
}