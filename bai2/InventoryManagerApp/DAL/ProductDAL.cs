using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using InventoryManagerApp.DTO;

namespace InventoryManagerApp.DAL
{
    public class ProductDAL
    {
        private readonly BindingList<ProductDTO> _products;

        public ProductDAL()
        {
            _products = new BindingList<ProductDTO>
            {
                new ProductDTO { ProductId = "SP001", ProductName = "iPhone 15 Pro Max", Category = "Điện thoại", Price = 29990000, Quantity = 10, ImagePath = "" },
                new ProductDTO { ProductId = "SP002", ProductName = "MacBook Air M3", Category = "Laptop", Price = 27500000, Quantity = 5, ImagePath = "" }
            };
        }

        public BindingList<ProductDTO> GetAll() => _products;

        public void Insert(ProductDTO item) => _products.Add(item);

        public void Update(ProductDTO target, ProductDTO source)
        {
            target.ProductName = source.ProductName;
            target.Category = source.Category;
            target.Price = source.Price;
            target.Quantity = source.Quantity;
            target.ImagePath = source.ImagePath;
        }

        public void Delete(ProductDTO item) => _products.Remove(item);

        // Ghi danh sách ra file CSV
        public void ExportToCsv(string filePath)
        {
            var sb = new StringBuilder();
            // Dòng tiêu đề
            sb.AppendLine("ProductId,ProductName,Category,Price,Quantity,ImagePath");

            foreach (var p in _products)
            {
                // Bao ngoặc kép để tránh lỗi nếu tên sản phẩm hoặc đường dẫn có dấu phẩy
                string name = $"\"{p.ProductName?.Replace("\"", "\"\"")}\"";
                string cat = $"\"{p.Category?.Replace("\"", "\"\"")}\"";
                string img = $"\"{p.ImagePath?.Replace("\"", "\"\"")}\"";

                sb.AppendLine($"{p.ProductId},{name},{cat},{p.Price},{p.Quantity},{img}");
            }

            // Encoding.UTF8 có BOM giúp Excel hiển thị đúng tiếng Việt
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        // Đọc file CSV và nạp đè vào BindingList
        public int ImportFromCsv(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            var importedList = new List<ProductDTO>();

            // Bỏ qua dòng đầu tiên (Header)
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] cols = ParseCsvLine(lines[i]);
                if (cols.Length < 5) continue;

                decimal.TryParse(cols[3], out decimal price);
                int.TryParse(cols[4], out int qty);

                importedList.Add(new ProductDTO
                {
                    ProductId = cols[0].Trim(),
                    ProductName = cols[1].Trim(),
                    Category = cols[2].Trim(),
                    Price = price,
                    Quantity = qty,
                    ImagePath = cols.Length >= 6 ? cols[5].Trim() : ""
                });
            }

            _products.Clear();
            foreach (var item in importedList)
            {
                _products.Add(item);
            }

            return importedList.Count;
        }

        // Tách cột CSV an toàn kể cả khi có dấu phẩy bên trong ngoặc kép
        private string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            var current = new StringBuilder();

            foreach (char c in line)
            {
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
            result.Add(current.ToString());
            return result.ToArray();
        }
    }
}