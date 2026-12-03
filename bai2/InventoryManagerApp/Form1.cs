using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using InventoryManagerApp.BUS;
using InventoryManagerApp.DTO;

namespace InventoryManagerApp.GUI
{
    public partial class frmInventoryManager : Form
    {
        private readonly ProductBUS _productBUS;
        private readonly BindingSource _bindingSource;
        private string _selectedImagePath = "";

        public frmInventoryManager()
        {
            InitializeComponent();
            _productBUS = new ProductBUS();
            _bindingSource = new BindingSource();
        }

        private void frmInventoryManager_Load(object sender, EventArgs e)
        {
            AssignToolStripIcons();
            LoadCategories();
            ConfigureDataGridView();
            SetupDataBinding();
            UpdateStatusBar();
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // Gán biểu tượng hệ thống chuẩn cho các nút trên ToolStrip (không cần import file icon ngoài)
        private void AssignToolStripIcons()
        {
            tsbOpen.Image = SystemIcons.Application.ToBitmap();
            tsbSave.Image = SystemIcons.Shield.ToBitmap();
            tsbImport.Image = SystemIcons.Information.ToBitmap();
            tsbExport.Image = SystemIcons.Question.ToBitmap();
            tsbExit.Image = SystemIcons.Error.ToBitmap();
        }

        private void LoadCategories()
        {
            cboCategory.DataSource = _productBUS.GetCategories();
            cboCategory.SelectedIndex = -1;
        }

        private void ConfigureDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.Columns.Clear();

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductId",
                HeaderText = "Mã SP",
                DataPropertyName = "ProductId",
                FillWeight = 12
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductName",
                HeaderText = "Tên sản phẩm",
                DataPropertyName = "ProductName",
                FillWeight = 30
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Danh mục",
                DataPropertyName = "Category",
                FillWeight = 18
            });

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = "Price",
                FillWeight = 15
            };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns.Add(colPrice);

            var colQuantity = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Tồn kho",
                DataPropertyName = "Quantity",
                FillWeight = 10
            };
            colQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.Columns.Add(colQuantity);

            // Chỉ hiển thị tên file ảnh để tối ưu hiệu năng
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colImage",
                HeaderText = "Tệp hình ảnh",
                DataPropertyName = "ImageFileName",
                FillWeight = 15
            });
        }

        private void SetupDataBinding()
        {
            var products = _productBUS.GetProducts();
            // Tự động cập nhật StatusStrip mỗi khi BindingList thay đổi (Thêm/Sửa/Xóa/Import)
            products.ListChanged += (s, e) => UpdateStatusBar();

            _bindingSource.DataSource = products;
            _bindingSource.CurrentChanged += BindingSource_CurrentChanged;
            dgvProducts.DataSource = _bindingSource;

            txtProductId.DataBindings.Add("Text", _bindingSource, "ProductId", true, DataSourceUpdateMode.Never);
            txtProductName.DataBindings.Add("Text", _bindingSource, "ProductName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, "Price", true, DataSourceUpdateMode.Never, "", "N0");
            numQuantity.DataBindings.Add("Value", _bindingSource, "Quantity", true, DataSourceUpdateMode.Never);
        }

        // Khi chọn dòng trên Grid -> nạp ảnh tương ứng lên PictureBox
        private void BindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (_bindingSource.Current is ProductDTO current)
            {
                _selectedImagePath = current.ImagePath;
                DisplayProductImage(_selectedImagePath);
            }
        }

        // Nạp ảnh an toàn bằng FileStream để không khóa file trên ổ cứng
        private void DisplayProductImage(string path)
        {
            if (picProductImage.Image != null)
            {
                picProductImage.Image.Dispose();
                picProductImage.Image = null;
            }

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    picProductImage.Image = Image.FromStream(fs);
                }
            }
        }

        // 1. Xử lý chọn ảnh (OpenFileDialog)
        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            if (ofdImage.ShowDialog() == DialogResult.OK)
            {
                _selectedImagePath = ofdImage.FileName;
                DisplayProductImage(_selectedImagePath);
            }
        }

        private bool ValidateInput(out decimal parsedPrice)
        {
            bool isValid = true;
            parsedPrice = 0;
            errProvider.Clear();

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errProvider.SetError(txtProductName, "Tên sản phẩm không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex == -1)
            {
                errProvider.SetError(cboCategory, "Vui lòng chọn danh mục.");
                isValid = false;
            }

            string rawPrice = txtPrice.Text.Replace(",", "").Replace(".", "").Trim();
            if (!decimal.TryParse(rawPrice, out parsedPrice) || parsedPrice < 0)
            {
                errProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ >= 0.");
                isValid = false;
            }

            return isValid;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price)) return;

            var newProduct = new ProductDTO
            {
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = _selectedImagePath
            };

            _productBUS.AddProduct(newProduct);
            _bindingSource.MoveLast();
            MessageBox.Show("Thêm sản phẩm vào kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price)) return;

            var current = (ProductDTO)_bindingSource.Current;
            var updated = new ProductDTO
            {
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = _selectedImagePath
            };

            _productBUS.UpdateProduct(current, updated);
            MessageBox.Show("Cập nhật thông tin sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var current = (ProductDTO)_bindingSource.Current;
            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa '{current.ProductName}'?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _productBUS.DeleteProduct(current);
                if (_bindingSource.Count == 0) ClearInputs();
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();

        private void ClearInputs()
        {
            errProvider.Clear();
            dgvProducts.ClearSelection();

            txtProductId.Text = "(Tự động tạo)";
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Text = "0";
            numQuantity.Value = 0;

            _selectedImagePath = "";
            DisplayProductImage("");
            txtProductName.Focus();
        }

        // 2. Xuất báo cáo CSV (SaveFileDialog)
        private void ExportCsv_Click(object sender, EventArgs e)
        {
            sfdCsv.FileName = $"BaoCaoKho_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            if (sfdCsv.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _productBUS.ExportCsv(sfdCsv.FileName);
                    MessageBox.Show("Xuất báo cáo CSV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xuất file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 3. Nhập dữ liệu CSV (OpenFileDialog)
        private void ImportCsv_Click(object sender, EventArgs e)
        {
            if (ofdCsv.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int count = _productBUS.ImportCsv(ofdCsv.FileName);
                    MessageBox.Show($"Đã nhập thành công {count} sản phẩm từ file CSV!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi định dạng file CSV: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 4. Cập nhật StatusStrip & Đồng hồ thời gian thực
        private void UpdateStatusBar()
        {
            int totalQty = _productBUS.GetTotalQuantity();
            decimal totalVal = _productBUS.GetTotalInventoryValue();

            lblTotalQuantity.Text = $"Tổng số lượng tồn: {totalQty:N0}";
            lblTotalValue.Text = $"Tổng giá trị kho: {totalVal:N0} VNĐ";
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // 5. Xác nhận thoát ứng dụng (dùng chung cho nút Exit, Menu Exit và nút X góc phải Form)
        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmInventoryManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình quản lý kho không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}