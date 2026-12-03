using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using InventoryManagerApp.DAL;
using InventoryManagerApp.DTO;

namespace InventoryManagerApp.BUS
{
    public class ProductBUS
    {
        private readonly ProductDAL _dal;

        public ProductBUS()
        {
            _dal = new ProductDAL();
        }

        public BindingList<ProductDTO> GetProducts() => _dal.GetAll();

        public List<string> GetCategories() => new List<string>
        {
            "Điện thoại", "Laptop", "Máy tính bảng", "Phụ kiện", "Thiết bị âm thanh"
        };

        public string GenerateNewId()
        {
            var list = _dal.GetAll();
            if (list.Count == 0) return "SP001";

            int max = list
                .Select(p => int.TryParse(p.ProductId.Replace("SP", ""), out int n) ? n : 0)
                .Max();

            return $"SP{(max + 1):D3}";
        }

        public void AddProduct(ProductDTO p)
        {
            p.ProductId = GenerateNewId();
            _dal.Insert(p);
        }

        public void UpdateProduct(ProductDTO target, ProductDTO source) => _dal.Update(target, source);

        public void DeleteProduct(ProductDTO p) => _dal.Delete(p);

        public void ExportCsv(string filePath) => _dal.ExportToCsv(filePath);

        public int ImportCsv(string filePath) => _dal.ImportFromCsv(filePath);

        // Thống kê phục vụ StatusStrip
        public int GetTotalQuantity() => _dal.GetAll().Sum(p => p.Quantity);

        public decimal GetTotalInventoryValue() => _dal.GetAll().Sum(p => p.Price * p.Quantity);
    }
}