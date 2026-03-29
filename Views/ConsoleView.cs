using System;
using InventoryApp.ViewModels;
using InventoryApp.Models;

namespace InventoryApp.Views
{
    public class ConsoleView
    {
        private readonly InventoryViewModel _viewModel;

        public ConsoleView()
        {
            _viewModel = new InventoryViewModel();
            _viewModel.SeedData();
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n--- Asset Tracker ---");
                Console.WriteLine("1. Show all devices");
                Console.WriteLine("2. Show expired devices");
                Console.WriteLine("3. Add computer");
                Console.WriteLine("4. Add smartphone");
                Console.WriteLine("9. Exit");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowDevices(_viewModel.GetAllDevices());
                        break;

                    case "2":
                        ShowDevices(_viewModel.GetExpiredDevices());
                        break;

                    case "3":
                        AddComputer();
                        break;

                    case "4":
                        AddSmartphone();
                        break;

                    case "9":
                        return;
                }
            }
        }

        private void ShowDevices(System.Collections.Generic.List<Device> devices)
        {
            foreach (var d in devices)
            {
                Console.WriteLine($"\nModel: {d.ModelName}");
                Console.WriteLine($"Price: {d.Price}");
                Console.WriteLine($"Expired: {d.IsExpired}");
                Console.WriteLine($"Remaining Years: {d.RemainingYears}");
            }
        }

        private void AddComputer()
        {
            Console.Write("Model: ");
            string model = Console.ReadLine();

            Console.Write("Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("CPU: ");
            string cpu = Console.ReadLine();

            Console.Write("RAM: ");
            int ram = int.Parse(Console.ReadLine());

            _viewModel.AddDevice(new Computer
            {
                ModelName = model,
                Price = price,
                PurchaseDate = DateTime.Now,
                CPU = cpu,
                RAM = ram
            });
        }

        private void AddSmartphone()
        {
            Console.Write("Model: ");
            string model = Console.ReadLine();

            Console.Write("Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("OS: ");
            string os = Console.ReadLine();

            Console.Write("Storage: ");
            int storage = int.Parse(Console.ReadLine());

            _viewModel.AddDevice(new Smartphone
            {
                ModelName = model,
                Price = price,
                PurchaseDate = DateTime.Now,
                OS = os,
                Storage = storage
            });
        }
    }
}