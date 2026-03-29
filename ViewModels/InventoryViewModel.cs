using System;
using System.Collections.Generic;
using InventoryApp.Models;

namespace InventoryApp.ViewModels
{
    public class InventoryViewModel
    {
        public List<Device> Devices { get; set; } = new List<Device>();

        public void SeedData()
        {
            Devices.Add(new Computer
            {
                ModelName = "Dell XPS 15",
                PurchaseDate = new DateTime(2022, 3, 10),
                Price = 1800,
                CPU = "Intel i7",
                RAM = 16
            });

            Devices.Add(new Smartphone
            {
                ModelName = "iPhone 13",
                PurchaseDate = new DateTime(2021, 8, 5),
                Price = 999,
                OS = "iOS",
                Storage = 128
            });
        }

        public void AddDevice(Device device)
        {
            Devices.Add(device);
        }

           public List<Device> GetExpiredDevices()
        {
            return Devices.FindAll(d => d.IsExpired);
        }

        public List<Device> GetAllDevices()
        {
            return Devices;
        }
    }
}