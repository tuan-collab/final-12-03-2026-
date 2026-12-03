using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using DeviceManagerApp.DAL;
using DeviceManagerApp.DTO;

namespace DeviceManagerApp.BUS
{
    public class DeviceBUS
    {
        private readonly DeviceDAL _deviceDAL;

        public DeviceBUS()
        {
            _deviceDAL = new DeviceDAL();
        }

        public BindingList<DeviceDTO> GetDevices()
        {
            return _deviceDAL.GetAllDevices();
        }

        public List<string> GetCategories()
        {
            return new List<string>
            {
                "Điện thoại",
                "Laptop",
                "Máy tính bảng",
                "Phụ kiện",
                "Thiết bị âm thanh"
            };
        }

        // Sinh mã tự động dựa trên mã lớn nhất hiện có (VD: TB003 -> TB004)
        public string GenerateNewDeviceId()
        {
            var list = _deviceDAL.GetAllDevices();
            if (list.Count == 0) return "TB001";

            int maxId = list
                .Select(d => int.TryParse(d.DeviceId.Replace("TB", ""), out int num) ? num : 0)
                .Max();

            return $"TB{(maxId + 1):D3}";
        }

        public void AddDevice(DeviceDTO device)
        {
            device.DeviceId = GenerateNewDeviceId();
            _deviceDAL.Insert(device);
        }

        public void UpdateDevice(DeviceDTO targetDevice, DeviceDTO updatedInfo)
        {
            _deviceDAL.Update(targetDevice, updatedInfo);
        }

        public void DeleteDevice(DeviceDTO device)
        {
            _deviceDAL.Delete(device);
        }
    }
}