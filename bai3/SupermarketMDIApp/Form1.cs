using System;
using System.Linq;
using System.Windows.Forms;

namespace SupermarketMDIApp.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        // Scenario A: Hàm dùng chung mở Form con MDI (kiểm tra tồn tại -> Activate hoặc tạo mới)
        private void OpenChildForm<T>() where T : Form, new()
        {
            Form existingForm = this.MdiChildren.FirstOrDefault(f => f is T);
            if (existingForm != null)
            {
                if (existingForm.WindowState == FormWindowState.Minimized)
                    existingForm.WindowState = FormWindowState.Normal;
                existingForm.Activate();
                return;
            }

            T childForm = new T();
            childForm.MdiParent = this;
            childForm.Show();
        }

        // Phương thức public an toàn để Form con điều khiển ProgressBar & Status của Form Cha
        public void SetGlobalProgress(bool isVisible, int percent = 0, string message = null)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => SetGlobalProgress(isVisible, percent, message)));
                return;
            }

            prgGlobal.Visible = isVisible;
            prgGlobal.Value = Math.Max(0, Math.Min(100, percent));
            if (!string.IsNullOrEmpty(message))
            {
                lblSyncStatus.Text = message;
            }
        }

        private void mnuProductManager_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmProductCatalog>();
        }

        private void mnuImportExport_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmProductCatalog>();
        }

        private void mnuRevenueReport_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmAsyncReport>();
        }

        // Sắp xếp cửa sổ MDI
        private void mnuCascade_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.Cascade);
        private void mnuTileHorizontal_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileHorizontal);
        private void mnuTileVertical_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileVertical);

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất phiên làm việc hiện tại?", "Đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (Form child in this.MdiChildren) child.Close();
                lblCurrentUser.Text = "Người dùng: Chưa đăng nhập";
                lblSyncStatus.Text = "Đã đăng xuất hệ thống.";
            }
        }

        private void mnuExit_Click(object sender, EventArgs e) => this.Close();

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát khỏi hệ thống MDI?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}