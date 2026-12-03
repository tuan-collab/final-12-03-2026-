using System;
using System.Windows.Forms;
using DeviceManagerApp.BUS;
using DeviceManagerApp.DTO;

namespace DeviceManagerApp.GUI
{
    public partial class frmDeviceManager : Form
    {
        private readonly DeviceBUS _deviceBUS;
        private readonly BindingSource _bindingSource;

        public frmDeviceManager()
        {
            InitializeComponent();
            _deviceBUS = new DeviceBUS();
            _bindingSource = new BindingSource();
        }

        private void frmDeviceManager_Load(object sender, EventArgs e)
        {
            LoadCategories();
            ConfigureDataGridView();
            SetupDataBinding();
        }

        private void LoadCategories()
        {
            cboCategory.DataSource = _deviceBUS.GetCategories();
            cboCategory.SelectedIndex = -1;
        }

        private void ConfigureDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.MultiSelect = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDevices.Columns.Clear();

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceId",
                HeaderText = "Mã TB",
                DataPropertyName = "DeviceId",
                FillWeight = 15
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = "DeviceName",
                FillWeight = 35
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại thiết bị",
                DataPropertyName = "Category",
                FillWeight = 20
            });

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = "Price",
                FillWeight = 18
            };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDevices.Columns.Add(colPrice);

            var colQuantity = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Tồn kho",
                DataPropertyName = "Quantity",
                FillWeight = 12
            };
            colQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDevices.Columns.Add(colQuantity);
        }

        private void SetupDataBinding()
        {
            // Lấy BindingList từ BUS gắn vào BindingSource
            _bindingSource.DataSource = _deviceBUS.GetDevices();
            dgvDevices.DataSource = _bindingSource;

            // Ràng buộc 2 chiều với Control (DataSourceUpdateMode.Never để tránh sửa nhầm khi đang gõ)
            txtDeviceId.DataBindings.Add("Text", _bindingSource, "DeviceId", true, DataSourceUpdateMode.Never);
            txtDeviceName.DataBindings.Add("Text", _bindingSource, "DeviceName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, "Price", true, DataSourceUpdateMode.Never, "", "N0");
            numQuantity.DataBindings.Add("Value", _bindingSource, "Quantity", true, DataSourceUpdateMode.Never);
        }

        private bool ValidateInput(out decimal parsedPrice)
        {
            bool isValid = true;
            parsedPrice = 0;
            errProvider.Clear();

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errProvider.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex == -1)
            {
                errProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị.");
                isValid = false;
            }

            string rawPrice = txtPrice.Text.Replace(",", "").Replace(".", "").Trim();
            if (!decimal.TryParse(rawPrice, out parsedPrice) || parsedPrice < 0)
            {
                errProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và lớn hơn hoặc bằng 0.");
                isValid = false;
            }

            return isValid;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price)) return;

            var newDevice = new DeviceDTO
            {
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            _deviceBUS.AddDevice(newDevice);
            _bindingSource.MoveLast();
            MessageBox.Show("Thêm thiết bị mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price)) return;

            var currentDevice = (DeviceDTO)_bindingSource.Current;
            var updatedInfo = new DeviceDTO
            {
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            _deviceBUS.UpdateDevice(currentDevice, updatedInfo);
            MessageBox.Show("Cập nhật thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var currentDevice = (DeviceDTO)_bindingSource.Current;
            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị '{currentDevice.DeviceName}'?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _deviceBUS.DeleteDevice(currentDevice);
                if (_bindingSource.Count == 0)
                {
                    ClearInputs();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            errProvider.Clear();
            dgvDevices.ClearSelection();

            txtDeviceId.Text = "(Tự động tạo)";
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Text = "0";
            numQuantity.Value = 0;

            txtDeviceName.Focus();
        }
    }
}