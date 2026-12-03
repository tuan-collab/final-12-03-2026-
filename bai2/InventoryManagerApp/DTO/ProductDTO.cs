using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace InventoryManagerApp.DTO
{
    public class ProductDTO : INotifyPropertyChanged
    {
        private string _productId;
        private string _productName;
        private string _category;
        private decimal _price;
        private int _quantity;
        private string _imagePath;

        public string ProductId
        {
            get => _productId;
            set { _productId = value; OnPropertyChanged(); }
        }

        public string ProductName
        {
            get => _productName;
            set { _productName = value; OnPropertyChanged(); }
        }

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        public int Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(); }
        }

        public string ImagePath
        {
            get => _imagePath;
            set
            {
                _imagePath = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ImageFileName));
            }
        }

        // Thuộc tính phụ chỉ hiển thị tên file trên Grid cho gọn
        public string ImageFileName => string.IsNullOrWhiteSpace(ImagePath)
            ? "(Chưa có ảnh)"
            : Path.GetFileName(ImagePath);

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}