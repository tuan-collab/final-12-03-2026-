using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SupermarketMDIApp.BUS;
using SupermarketMDIApp.DTO;

namespace SupermarketMDIApp.GUI
{
    public partial class frmProductCatalog : Form
    {
        private readonly ProductBUS _productBUS = new ProductBUS();
        private readonly BindingSource _bindingSource = new BindingSource();
        private string _selectedImagePath = "";

        public frmProductCatalog()
        {
            InitializeComponent();
        }

        private void frmProductCatalog_Load(object sender, EventArgs e)
        {
            cboCategory.DataSource = _productBUS.GetCategories();
            cboCategory.SelectedIndex = -1;

            ConfigureGrid();
            SetupBinding();
        }

        private void ConfigureGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.Columns.Clear();

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã SP", DataPropertyName = "ProductId", FillWeight = 12 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên sản phẩm", DataPropertyName = "ProductName", FillWeight = 30 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Danh mục", DataPropertyName = "Category", FillWeight = 18 });

            var colPrice = new DataGridViewTextBoxColumn { HeaderText = "Đơn giá", DataPropertyName = "Price", FillWeight = 15 };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns.Add(colPrice);

            var colQty = new DataGridViewTextBoxColumn { HeaderText = "Tồn kho", DataPropertyName = "Quantity", FillWeight = 10 };
            colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.Columns.Add(colQty);

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "File ảnh", DataPropertyName = "ImageFileName", FillWeight = 15 });
        }

        private void SetupBinding()
        {
            _bindingSource.DataSource = _productBUS.GetProducts();
            _bindingSource.CurrentChanged += (s, e) =>
            {
                if (_bindingSource.Current is ProductDTO p)
                {
                    _selectedImagePath = p.ImagePath;
                    LoadImageSafe(_selectedImagePath);
                }
            };

            dgvProducts.DataSource = _bindingSource;
            txtProductId.DataBindings.Add("Text", _bindingSource, "ProductId", true, DataSourceUpdateMode.Never);
            txtProductName.DataBindings.Add("Text", _bindingSource, "ProductName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, "Price", true, DataSourceUpdateMode.Never, "", "N0");
            numQuantity.DataBindings.Add("Value", _bindingSource, "Quantity", true, DataSourceUpdateMode.Never);
        }

        private void LoadImageSafe(string path)
        {
            if (picProductImage.Image != null) { picProductImage.Image.Dispose(); picProductImage.Image = null; }
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    picProductImage.Image = Image.FromStream(fs);
            }
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            if (ofdImage.ShowDialog() == DialogResult.OK)
            {
                _selectedImagePath = ofdImage.FileName;
                LoadImageSafe(_selectedImagePath);
            }
        }

        private bool ValidateInput(out decimal price)
        {
            bool valid = true;
            price = 0;
            errProvider.Clear();

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errProvider.SetError(txtProductName, "Tên sản phẩm không được để trống!");
                valid = false;
            }
            if (cboCategory.SelectedIndex == -1)
            {
                errProvider.SetError(cboCategory, "Chưa chọn danh mục!");
                valid = false;
            }
            string rawPrice = txtPrice.Text.Replace(",", "").Replace(".", "").Trim();
            if (!decimal.TryParse(rawPrice, out price) || price < 0)
            {
                errProvider.SetError(txtPrice, "Đơn giá không hợp lệ!");
                valid = false;
            }
            return valid;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price)) return;
            _productBUS.AddProduct(new ProductDTO
            {
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = _selectedImagePath
            });
            _bindingSource.MoveLast();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!(_bindingSource.Current is ProductDTO current) || !ValidateInput(out decimal price)) return;
            _productBUS.UpdateProduct(current, new ProductDTO
            {
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = _selectedImagePath
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current is ProductDTO current &&
                MessageBox.Show($"Xóa sản phẩm '{current.ProductName}'?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _productBUS.DeleteProduct(current);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            errProvider.Clear();
            dgvProducts.ClearSelection();
            txtProductId.Text = "(Tự động tạo)";
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Text = "0";
            numQuantity.Value = 0;
            _selectedImagePath = "";
            LoadImageSafe("");
        }

        private void btnImportCsv_Click(object sender, EventArgs e)
        {
            if (ofdCsv.ShowDialog() == DialogResult.OK)
            {
                int count = _productBUS.ImportCsv(ofdCsv.FileName);
                MessageBox.Show($"Đã nạp {count} sản phẩm từ CSV!", "Thông báo");
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            sfdCsv.FileName = $"SanPham_{DateTime.Now:yyyyMMdd}.csv";
            if (sfdCsv.ShowDialog() == DialogResult.OK)
            {
                _productBUS.ExportCsv(sfdCsv.FileName);
                MessageBox.Show("Xuất CSV thành công!", "Thông báo");
            }
        }
    }
}