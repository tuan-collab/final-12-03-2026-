using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SupermarketMDIApp.BUS;
using SupermarketMDIApp.DTO;

namespace SupermarketMDIApp.GUI
{
    public partial class frmAsyncReport : Form
    {
        private readonly ReportBUS _reportBUS = new ReportBUS();
        private readonly BindingList<RevenueReportDTO> _reportList = new BindingList<RevenueReportDTO>();
        private readonly BindingSource _bindingSource = new BindingSource();

        // Quản lý hủy tác vụ khi đóng Form
        private CancellationTokenSource _reportCts;
        private CancellationTokenSource _syncWorkerCts;
        private bool _isSyncRunning = false;

        public frmAsyncReport()
        {
            InitializeComponent();
        }

        private void frmAsyncReport_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
            _bindingSource.DataSource = _reportList;
            dgvReport.DataSource = _bindingSource;
        }

        private void ConfigureGrid()
        {
            dgvReport.AutoGenerateColumns = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.Columns.Clear();

            dgvReport.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã giao dịch", DataPropertyName = "TransactionId", FillWeight = 15 });

            var colTime = new DataGridViewTextBoxColumn { HeaderText = "Thời gian", DataPropertyName = "Timestamp", FillWeight = 18 };
            colTime.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            dgvReport.Columns.Add(colTime);

            dgvReport.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Chi nhánh", DataPropertyName = "BranchName", FillWeight = 20 });

            var colOrders = new DataGridViewTextBoxColumn { HeaderText = "Số đơn", DataPropertyName = "OrderCount", FillWeight = 10 };
            colOrders.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvReport.Columns.Add(colOrders);

            var colRev = new DataGridViewTextBoxColumn { HeaderText = "Doanh thu", DataPropertyName = "TotalRevenue", FillWeight = 17 };
            colRev.DefaultCellStyle.Format = "N0";
            colRev.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvReport.Columns.Add(colRev);

            dgvReport.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nguồn dữ liệu", DataPropertyName = "SyncSource", FillWeight = 20 });
        }

        // =========================================================================
        // SCENARIO B: TẢI DỮ LIỆU BẤT ĐỒNG BỘ (ASYNC / AWAIT + PROGRESSBAR MDI)
        // =========================================================================
        private async void btnLoadReport_Click(object sender, EventArgs e)
        {
            btnLoadReport.Enabled = false;
            btnLoadReport.Text = "Đang tổng hợp dữ liệu...";
            _reportCts = new CancellationTokenSource();

            var mainForm = this.MdiParent as frmMain;

            // IProgress<int> tự động marshall dữ liệu từ Thread phụ về UI Thread an toàn
            var progressIndicator = new Progress<int>(percent =>
            {
                mainForm?.SetGlobalProgress(true, percent, $"Đang tải báo cáo doanh thu từ Server... ({percent}%)");
            });

            try
            {
                mainForm?.SetGlobalProgress(true, 0, "Đang kết nối máy chủ dữ liệu...");

                // Đẩy tác vụ nặng xuống Thread phụ và await không làm đơ UI
                var data = await _reportBUS.LoadRevenueReportAsync(progressIndicator, _reportCts.Token);

                _reportList.Clear();
                foreach (var item in data)
                {
                    _reportList.Add(item);
                }

                UpdateTotalRevenueLabel();
                mainForm?.SetGlobalProgress(false, 100, "Tải báo cáo doanh thu hoàn tất!");
            }
            catch (OperationCanceledException)
            {
                mainForm?.SetGlobalProgress(false, 0, "Đã hủy tác vụ tải báo cáo.");
            }
            catch (Exception ex)
            {
                mainForm?.SetGlobalProgress(false, 0, "Lỗi tải báo cáo!");
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    btnLoadReport.Enabled = true;
                    btnLoadReport.Text = "Tải Báo Cáo Doanh Thu (Async)";
                }
            }
        }

        // =========================================================================
        // SCENARIO C: CẬP NHẬT UI AN TOÀN TỪ BACKGROUND THREAD (CROSS-THREAD SAFE)
        // =========================================================================
        private void btnToggleRealtimeSync_Click(object sender, EventArgs e)
        {
            if (!_isSyncRunning)
            {
                StartBackgroundSyncWorker();
            }
            else
            {
                StopBackgroundSyncWorker();
            }
        }

        private void StartBackgroundSyncWorker()
        {
            _isSyncRunning = true;
            _syncWorkerCts = new CancellationTokenSource();
            var token = _syncWorkerCts.Token;

            btnToggleRealtimeSync.Text = "Dừng Đồng Bộ Ngầm";
            btnToggleRealtimeSync.BackColor = Color.IndianRed;

            // Khởi chạy tiến trình ngầm trên Thread Pool tách biệt hoàn toàn với UI Thread
            Task.Run(async () =>
            {
                int packetCounter = 0;

                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(2000, token); // Quét định kỳ mỗi 2 giây
                        packetCounter++;

                        // Lấy gói dữ liệu mới ở Thread phụ
                        RevenueReportDTO newPacket = _reportBUS.PollNewOrderSync();

                        // BẮT BUỘC: Kiểm tra InvokeRequired và dùng this.Invoke() trước khi chạm vào Control UI
                        AppendRealtimeDataSafe(newPacket, packetCounter);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                }
            }, token);
        }

        private void StopBackgroundSyncWorker()
        {
            _isSyncRunning = false;
            _syncWorkerCts?.Cancel();

            btnToggleRealtimeSync.Text = "Bật Đồng Bộ Ngầm (2s/lần)";
            btnToggleRealtimeSync.BackColor = Color.SeaGreen;
            lblRealtimeInfo.Text = "Tiến trình đồng bộ ngầm: Đã tạm dừng";
            lblRealtimeInfo.ForeColor = Color.DimGray;
        }

        // Phương thức đảm bảo Thread-Safety tuyệt đối khi cập nhật Label & DataGridView
        private void AppendRealtimeDataSafe(RevenueReportDTO newPacket, int packetCount)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;

            if (this.InvokeRequired)
            {
                // Chuyển ngữ cảnh thực thi từ Background Thread về UI Thread
                this.Invoke(new Action(() => AppendRealtimeDataSafe(newPacket, packetCount)));
                return;
            }

            // Đoạn code dưới đây chỉ chạy trên UI Thread:
            _reportList.Insert(0, newPacket); // Chèn dòng mới lên đầu DataGridView
            lblRealtimeInfo.ForeColor = Color.DarkGreen;
            lblRealtimeInfo.Text = $"[Thread phụ -> UI Invoke] Lần quét #{packetCount}: Nhận {newPacket.OrderCount} đơn mới từ {newPacket.BranchName} lúc {newPacket.Timestamp:HH:mm:ss}";
            UpdateTotalRevenueLabel();

            if (this.MdiParent is frmMain mainForm)
            {
                mainForm.SetGlobalProgress(false, 0, $"Đồng bộ Real-time lần #{packetCount} thành công lúc {DateTime.Now:HH:mm:ss}");
            }
        }

        private void UpdateTotalRevenueLabel()
        {
            decimal total = _reportList.Sum(x => x.TotalRevenue);
            lblSummaryRevenue.Text = $"Tổng doanh thu hiển thị: {total:N0} VNĐ";
        }

        private void frmAsyncReport_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Hủy mọi tiến trình ngầm khi đóng Form con để tránh lỗi ObjectDisposedException
            _reportCts?.Cancel();
            _syncWorkerCts?.Cancel();
        }
    }
}