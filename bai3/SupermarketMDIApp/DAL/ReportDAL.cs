using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SupermarketMDIApp.DTO;

namespace SupermarketMDIApp.DAL
{
    public class ReportDAL
    {
        private readonly Random _rnd = new Random();
        private readonly string[] _branches = { "Siêu thị Hà Nội", "Siêu thị TP.HCM", "Siêu thị Đà Nẵng", "Siêu thị Cần Thơ" };

        // Giả lập truy vấn & tổng hợp dữ liệu lớn từ Server mất ~4 giây (chạy trên Background Thread)
        public async Task<List<RevenueReportDTO>> FetchHeavyRevenueDataAsync(IProgress<int> progress, CancellationToken token)
        {
            return await Task.Run(async () =>
            {
                var results = new List<RevenueReportDTO>();
                int totalSteps = 20; // 20 bước x 200ms = 4 giây

                for (int i = 1; i <= totalSteps; i++)
                {
                    token.ThrowIfCancellationRequested();

                    // Giả lập độ trễ I/O + tính toán nặng
                    await Task.Delay(200, token);

                    results.Add(new RevenueReportDTO
                    {
                        TransactionId = $"HD{DateTime.Now:HHmm}{i:D3}",
                        Timestamp = DateTime.Now.AddMinutes(-i * 15),
                        BranchName = _branches[_rnd.Next(_branches.Length)],
                        OrderCount = _rnd.Next(15, 120),
                        TotalRevenue = _rnd.Next(150, 950) * 100000m,
                        SyncSource = "Báo cáo tổng hợp Server"
                    });

                    // Báo cáo phần trăm tiến độ về UI Thread
                    progress?.Report((i * 100) / totalSteps);
                }

                return results;
            }, token);
        }

        // Tạo 1 gói dữ liệu đồng bộ ngầm mới (được gọi mỗi 2 giây từ Thread phụ)
        public RevenueReportDTO FetchRealtimeSyncPacket()
        {
            return new RevenueReportDTO
            {
                TransactionId = $"LIVE-{_rnd.Next(1000, 9999)}",
                Timestamp = DateTime.Now,
                BranchName = _branches[_rnd.Next(_branches.Length)],
                OrderCount = _rnd.Next(1, 10),
                TotalRevenue = _rnd.Next(5, 80) * 100000m,
                SyncSource = "Đồng bộ POS (Real-time)"
            };
        }
    }
}