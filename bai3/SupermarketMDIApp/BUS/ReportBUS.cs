using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SupermarketMDIApp.DAL;
using SupermarketMDIApp.DTO;

namespace SupermarketMDIApp.BUS
{
    public class ReportBUS
    {
        private readonly ReportDAL _reportDAL = new ReportDAL();

        public Task<List<RevenueReportDTO>> LoadRevenueReportAsync(IProgress<int> progress, CancellationToken token)
        {
            return _reportDAL.FetchHeavyRevenueDataAsync(progress, token);
        }

        public RevenueReportDTO PollNewOrderSync()
        {
            return _reportDAL.FetchRealtimeSyncPacket();
        }
    }
}