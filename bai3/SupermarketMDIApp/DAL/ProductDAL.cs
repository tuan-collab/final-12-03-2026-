using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using SupermarketMDIApp.DTO;

namespace SupermarketMDIApp.DAL
{
    public class ProductDAL
    {
        // Dùng static để dữ liệu đồng bộ xuyên suốt giữa các lần mở Form con trong MDI
        private static readonly BindingList<ProductDTO> _products = new BindingList<ProductDTO>
        {
            new ProductDTO { ProductId = "SP001", ProductName = "iPhone 15 Pro Max", Category = "Điện thoại", Price = 29990000, Quantity = 12, ImagePath = "" },
            new ProductDTO { ProductId = "SP002", ProductName = "MacBook Air M3", Category = "Laptop", Price = 27500000, Quantity = 7, ImagePath = "" },
            new ProductDTO { ProductId = "SP003", ProductName = "Loa JBL Charge 5", Category = "Thiết bị âm thanh", Price = 3490000, Quantity = 25, ImagePath = "" }
        };

        public BindingList<ProductDTO> GetAll() => _products;
        public void Insert(ProductDTO item) => _products.Add(item);
        public void Delete(ProductDTO item) => _products.Remove(item);

        public void Update(ProductDTO target, ProductDTO source)
        {
            target.ProductName = source.ProductName;
            target.Category = source.Category;
            target.Price = source.Price;
            target.Quantity = source.Quantity;
            target.ImagePath = source.ImagePath;
        }

        public void ExportToCsv(string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("ProductId,ProductName,Category,Price,Quantity,ImagePath");
            foreach (var p in _products)
            {
                sb.AppendLine($"{p.ProductId},\"{p.ProductName}\",\"{p.Category}\",{p.Price},{p.Quantity},\"{p.ImagePath}\"");
            }
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        public int ImportFromCsv(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            var list = new List<ProductDTO>();
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                string[] cols = lines[i].Split(',');
                if (cols.Length < 5) continue;

                decimal.TryParse(cols[3], out decimal price);
                int.TryParse(cols[4], out int qty);

                list.Add(new ProductDTO
                {
                    ProductId = cols[0].Trim('"'),
                    ProductName = cols[1].Trim('"'),
                    Category = cols[2].Trim('"'),
                    Price = price,
                    Quantity = qty,
                    ImagePath = cols.Length >= 6 ? cols[5].Trim('"') : ""
                });
            }

            _products.Clear();
            foreach (var item in list) _products.Add(item);
            return list.Count;
        }
    }
}