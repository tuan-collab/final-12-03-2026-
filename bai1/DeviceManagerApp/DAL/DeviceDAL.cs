using System.ComponentModel;
using DeviceManagerApp.DTO;

namespace DeviceManagerApp.DAL
{
    public class DeviceDAL
    {
        // Nguồn dữ liệu giả lập lưu trên bộ nhớ
        private readonly BindingList<DeviceDTO> _devices;

        public DeviceDAL()
        {
            _devices = new BindingList<DeviceDTO>
            {
                new DeviceDTO { DeviceId = "TB001", DeviceName = "iPhone 15 Pro Max", Category = "Điện thoại", Price = 29990000, Quantity = 15 },
                new DeviceDTO { DeviceId = "TB002", DeviceName = "MacBook Air M3", Category = "Laptop", Price = 27500000, Quantity = 8 },
                new DeviceDTO { DeviceId = "TB003", DeviceName = "Tai nghe Sony WH-1000XM5", Category = "Thiết bị âm thanh", Price = 6490000, Quantity = 20 }
            };
        }

        public BindingList<DeviceDTO> GetAllDevices()
        {
            return _devices;
        }

        public void Insert(DeviceDTO device)
        {
            _devices.Add(device);
        }

        public void Update(DeviceDTO targetDevice, DeviceDTO updatedInfo)
        {
            targetDevice.DeviceName = updatedInfo.DeviceName;
            targetDevice.Category = updatedInfo.Category;
            targetDevice.Price = updatedInfo.Price;
            targetDevice.Quantity = updatedInfo.Quantity;
        }

        public void Delete(DeviceDTO device)
        {
            _devices.Remove(device);
        }
    }
}