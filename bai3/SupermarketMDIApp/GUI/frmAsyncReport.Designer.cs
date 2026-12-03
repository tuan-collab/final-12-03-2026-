namespace SupermarketMDIApp.GUI
{
    partial class frmAsyncReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnLoadReport = new System.Windows.Forms.Button();
            this.btnToggleRealtimeSync = new System.Windows.Forms.Button();
            this.lblRealtimeInfo = new System.Windows.Forms.Label();
            this.lblSummaryRevenue = new System.Windows.Forms.Label();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlTop.Controls.Add(this.lblSummaryRevenue);
            this.pnlTop.Controls.Add(this.lblRealtimeInfo);
            this.pnlTop.Controls.Add(this.btnToggleRealtimeSync);
            this.pnlTop.Controls.Add(this.btnLoadReport);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(884, 95);
            this.pnlTop.TabIndex = 0;

            // btnLoadReport (Scenario B)
            this.btnLoadReport.BackColor = System.Drawing.Color.SteelBlue;
            this.btnLoadReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadReport.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLoadReport.ForeColor = System.Drawing.Color.White;
            this.btnLoadReport.Location = new System.Drawing.Point(16, 14);
            this.btnLoadReport.Name = "btnLoadReport";
            this.btnLoadReport.Size = new System.Drawing.Size(210, 36);
            this.btnLoadReport.Text = "Tải Báo Cáo Doanh Thu (Async)";
            this.btnLoadReport.UseVisualStyleBackColor = false;
            this.btnLoadReport.Click += new System.EventHandler(this.btnLoadReport_Click);

            // btnToggleRealtimeSync (Scenario C)
            this.btnToggleRealtimeSync.BackColor = System.Drawing.Color.SeaGreen;
            this.btnToggleRealtimeSync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleRealtimeSync.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnToggleRealtimeSync.ForeColor = System.Drawing.Color.White;
            this.btnToggleRealtimeSync.Location = new System.Drawing.Point(242, 14);
            this.btnToggleRealtimeSync.Name = "btnToggleRealtimeSync";
            this.btnToggleRealtimeSync.Size = new System.Drawing.Size(230, 36);
            this.btnToggleRealtimeSync.Text = "Bật Đồng Bộ Ngầm (2s/lần)";
            this.btnToggleRealtimeSync.UseVisualStyleBackColor = false;
            this.btnToggleRealtimeSync.Click += new System.EventHandler(this.btnToggleRealtimeSync_Click);

            // lblRealtimeInfo
            this.lblRealtimeInfo.AutoSize = true;
            this.lblRealtimeInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblRealtimeInfo.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblRealtimeInfo.Location = new System.Drawing.Point(16, 62);
            this.lblRealtimeInfo.Name = "lblRealtimeInfo";
            this.lblRealtimeInfo.Text = "Tiến trình đồng bộ ngầm: Đang tắt";

            // lblSummaryRevenue
            this.lblSummaryRevenue.AutoSize = true;
            this.lblSummaryRevenue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSummaryRevenue.ForeColor = System.Drawing.Color.Firebrick;
            this.lblSummaryRevenue.Location = new System.Drawing.Point(510, 22);
            this.lblSummaryRevenue.Name = "lblSummaryRevenue";
            this.lblSummaryRevenue.Text = "Tổng doanh thu hiển thị: 0 VNĐ";

            // dgvReport
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(0, 95);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.Size = new System.Drawing.Size(884, 396);
            this.dgvReport.TabIndex = 1;

            // frmAsyncReport
            this.ClientSize = new System.Drawing.Size(884, 491);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmAsyncReport";
            this.Text = "Báo cáo Thống kê Doanh thu & Đồng bộ Real-time";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmAsyncReport_FormClosing);
            this.Load += new System.EventHandler(this.frmAsyncReport_Load);

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Button btnLoadReport;
        private System.Windows.Forms.Button btnToggleRealtimeSync;
        private System.Windows.Forms.Label lblRealtimeInfo;
        private System.Windows.Forms.Label lblSummaryRevenue;
        private System.Windows.Forms.DataGridView dgvReport;
    }
}