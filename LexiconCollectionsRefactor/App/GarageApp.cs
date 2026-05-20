using LexiconCollectionsRefactor.Entities;
using LexiconCollectionsRefactor.Helpers;
using LexiconCollectionsRefactor.Interfaces;
using LexiconCollectionsRefactor.Services;
using System.Reflection;

namespace LexiconCollectionsRefactor.App
{
    public class GarageApp : IDisposable
    {
        private IGarageHandler<Vehicle> _handler;
        private static bool _appIsRunning = true;

        public GarageApp()
        {
            _handler = new GarageHandler();
        }

        public void Run()
        {
            ConsoleHelper.DisplayWithDivider(["Welcome, let's configure a new garage!"]);
            string garageName = string.Empty;
            int capacity = 0;

            while (capacity < 1)
            {
                InitializeGarage(out garageName, out capacity);
            }

            _handler.Create(garageName, capacity);

            do
            {
                DisplayMainMenu(_handler);
            }
            while (_appIsRunning);
        }

        public void Dispose() => CloseApp();
        private static void CloseApp() => _appIsRunning = false;

        private static void InitializeGarage(out string garageName, out int capacity)
        {
            garageName = ConsoleHelper.GetUserInput("\nGarage name: ");
            int? capacityTmp = int.TryParse(ConsoleHelper.GetUserInput("Capacity: "), out int parsedCapacity) ? parsedCapacity : null;

            if (capacityTmp == null)
            {
                capacity = 0;
                ConsoleHelper.Message("Invalid capacity input.", ConsoleHelper.MessageType.Error);
            }
            else if (capacityTmp < 1)
            {
                capacity = 0;
                ConsoleHelper.Message("Capacity must be more than 0.", ConsoleHelper.MessageType.Error);
            }
            else
                capacity = capacityTmp.Value;
        }

        private static void DisplayMainMenu(IGarageHandler<Vehicle> handler)
        {
            Menu.Display(out Menu.MenuSelections menuSelection);

            switch (menuSelection)
            {
                case Menu.MenuSelections.CloseApp:
                    CloseApp();
                    break;
                case Menu.MenuSelections.List:
                    DisplayListSubMenu(handler);
                    break;
                case Menu.MenuSelections.Add:
                    Vehicle? newVehicle = AddVehicle();
                    if (newVehicle != null && handler.ParkVehicle(newVehicle))
                        ConsoleHelper.Message("Vehicle added successfully.", ConsoleHelper.MessageType.Success);
                    else
                        ConsoleHelper.Message("Failed to add vehicle.", ConsoleHelper.MessageType.Error);
                    ConsoleHelper.GoBack();
                    break;
                case Menu.MenuSelections.Remove:
                    string vehicle = RemoveVehicle();
                    if (!string.IsNullOrEmpty(vehicle) && handler.RemoveVehicle(vehicle))
                        ConsoleHelper.Message("Vehicle removed successfully.", ConsoleHelper.MessageType.Success);
                    else
                        ConsoleHelper.Message("Failed to remove vehicle.", ConsoleHelper.MessageType.Error);
                    ConsoleHelper.GoBack();
                    break;
                case Menu.MenuSelections.Populate:
                    handler.Populate();
                    break;
                case Menu.MenuSelections.Save:
                    handler.Save();
                    break;
            }
        }

        private static void DisplayListSubMenu(IGarageHandler<Vehicle> handler)
        {
            Menu.DisplayListSubMenu(out Menu.SubMenuSelections subMenuSelection);

            switch (subMenuSelection)
            {
                case Menu.SubMenuSelections.All:
                    PrintVehicles(handler.GetAll());
                    ConsoleHelper.GoBack();
                    break;
                case Menu.SubMenuSelections.ByType:
                    PrintVehicles(handler.GetByType(GetVehicleTypeInput()));
                    ConsoleHelper.GoBack();
                    break;
                case Menu.SubMenuSelections.ByRegNo:
                    Vehicle? vehicleToFind = handler.GetByRegistrationNumber(ConsoleHelper.GetUserInput("Enter registration number: "));
                    if (vehicleToFind != null)
                        PrintVehicles(new List<Vehicle> { vehicleToFind });
                    else
                        ConsoleHelper.Message("Vehicle not found.", ConsoleHelper.MessageType.Error);
                    ConsoleHelper.GoBack();
                    break;
                case Menu.SubMenuSelections.ByProperty:
                    GetByProperties(handler);
                    ConsoleHelper.GoBack();
                    break;
            }
        }

        private static Vehicle? AddVehicle() => 
            VehicleService.CreateVehicle(GetVehicleTypeInput());

        private static Type GetVehicleTypeInput() => 
            ConsoleHelper.KeyboardConsoleSelection("Select vehicle type:", Extensions.GetDerivedTypes<Vehicle>(), ConsoleHelper.Directions.column);

        private static string RemoveVehicle() => 
            ConsoleHelper.GetUserInput("Enter registration number of vehicle to remove: ");

        private static void GetByProperties(IGarageHandler<Vehicle> handler)
        {
            var properties = Extensions.GetClassProperties<Vehicle>().Select(p => p.value).ToList();
            bool addFilter = true;
            List<(PropertyInfo property, string value)> filters = new();

            while (addFilter && properties.Count > 0)
            {
                Console.Clear();
                filters.Add((ConsoleHelper.KeyboardConsoleSelection("Select property to filter by:", properties.Select(p => (label: p.GetDisplayName(), value: p)).ToList(), ConsoleHelper.Directions.column), ConsoleHelper.GetUserInput("\nValue:")));
                properties.Remove(filters.Last().property);
                ConsoleHelper.InsertSpace();
                addFilter = properties.Count > 0 ? ConsoleHelper.YesNoUserSelection("Add another filter?") : false;
            }

            Console.Clear();
            Console.WriteLine("Filtering by:");
            foreach (var filter in filters)
            {
                Console.WriteLine($"{filter.property.GetDisplayName()}: {filter.value.ToTitleCase()}");
            }

            ConsoleHelper.InsertSpace();
            Console.WriteLine("Result:");
            PrintVehicles(handler.Filter(filters));
        }

        private static void PrintVehicles(IEnumerable<Vehicle> vehicles) =>
            vehicles.ToList().ForEach(v => Console.WriteLine(v));
    }
}
