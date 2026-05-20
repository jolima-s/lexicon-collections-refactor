using LexiconCollectionsRefactor.Entities;
using LexiconCollectionsRefactor.Entities.Vehicles;
using LexiconCollectionsRefactor.Helpers;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Linq;

namespace LexiconCollectionsRefactor.Services
{
    public static class VehicleService
    {
        public static Vehicle? CreateVehicle(Type vehicleType)
        {
            Vehicle? newVehicle = null;
            Console.Clear();

            switch (vehicleType)
            {
                case Type t when t == typeof(Airplane):
                    AddAirplane(out newVehicle);
                    break;
                case Type t when t == typeof(Boat):
                    AddBoat(out newVehicle);
                    break;
                case Type t when t == typeof(Bus):
                    AddBus(out newVehicle);
                    break;
                case Type t when t == typeof(Car):
                    AddCar(out newVehicle);
                    break;
                case Type t when t == typeof(Motorcycle):
                    AddMotorcycle(out newVehicle);
                    break;
            }

            return newVehicle;
        }

        private static List<(string label, PropertyInfo value)> GetClassProperties<T>() where T : class =>
            Extensions.GetClassProperties<T>();

        private static void AddAirplane(out Vehicle? newVehicle)
        {
            var properties = GetClassProperties<Airplane>();
            List<(string label, PropertyInfo property, string userInput)> propertiesUserInput = [];
            properties.ForEach(property =>
                {
                    if (property.value.PropertyType.IsEnum && property.value.PropertyType == typeof(Airplane.PropulsionType))
                        propertiesUserInput.Add((property.label, property.value, ConsoleHelper.KeyboardConsoleSelection($"{property.label}:", Enum.GetValues<Airplane.PropulsionType>().Cast<Airplane.PropulsionType>().Select(x => (x.GetDisplayName(), x)).ToList(), ConsoleHelper.Directions.column).ToString()));
                    else
                        propertiesUserInput.Add((property.label, property.value, ConsoleHelper.GetUserInput($"{property.label}: ")));
                }
            );

            try
            {
                newVehicle = new Airplane
                (
                    registrationNumber: propertiesUserInput.First(p => p.property.Name == nameof(Airplane.RegistrationNumber)).userInput.ToUpper(),
                    color: propertiesUserInput.First(p => p.property.Name == nameof(Airplane.Color)).userInput,
                    wheels: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Airplane.Wheels)).userInput),
                    year: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Airplane.Year)).userInput),
                    make: propertiesUserInput.First(p => p.property.Name == nameof(Airplane.Make)).userInput,
                    engineCount: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Airplane.EngineCount)).userInput),
                    propulsion: Enum.Parse<Airplane.PropulsionType>(propertiesUserInput.First(p => p.property.Name == nameof(Airplane.Propulsion)).userInput, ignoreCase: true)
                );
            }
            catch
            {
                newVehicle = null;
            }
        }

        private static void AddBoat(out Vehicle? newVehicle)
        {
            var properties = GetClassProperties<Boat>();
            List<(string label, PropertyInfo property, string userInput)> propertiesUserInput = [];
            properties.ForEach(property =>
            {
                if (property.value.PropertyType.IsEnum && property.value.PropertyType == typeof(Boat.BoatType))
                    propertiesUserInput.Add((property.label, property.value, ConsoleHelper.KeyboardConsoleSelection($"{property.label}:", Enum.GetValues<Boat.BoatType>().Cast<Boat.BoatType>().Select(x => (x.GetDisplayName(), x)).ToList(), ConsoleHelper.Directions.column).ToString()));
                else
                    propertiesUserInput.Add((property.label, property.value, ConsoleHelper.GetUserInput($"{property.label}: ")));
            }
            );

            try
            {
                newVehicle = new Boat
                (
                    registrationNumber: propertiesUserInput.First(p => p.property.Name == nameof(Boat.RegistrationNumber)).userInput.ToUpper(),
                    color: propertiesUserInput.First(p => p.property.Name == nameof(Boat.Color)).userInput,
                    wheels: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Boat.Wheels)).userInput),
                    year: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Boat.Year)).userInput),
                    make: propertiesUserInput.First(p => p.property.Name == nameof(Boat.Make)).userInput,
                    length: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Boat.Length)).userInput),
                    cabinCount: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Boat.CabinCount)).userInput),
                    type: Enum.Parse<Boat.BoatType>(propertiesUserInput.First(p => p.property.Name == nameof(Boat.BoatType)).userInput, ignoreCase: true)
                );
            }
            catch
            {
                newVehicle = null;
            }
        }

        private static void AddBus(out Vehicle? newVehicle)
        {
            var properties = GetClassProperties<Bus>();
            List<(string label, PropertyInfo property, string userInput)> propertiesUserInput = [];
            properties.ForEach(property => propertiesUserInput.Add((property.label, property.value, ConsoleHelper.GetUserInput($"{property.label}: "))));

            try
            {
                newVehicle = new Bus
                (
                    registrationNumber: propertiesUserInput.First(p => p.property.Name == nameof(Bus.RegistrationNumber)).userInput.ToUpper(),
                    color: propertiesUserInput.First(p => p.property.Name == nameof(Bus.Color)).userInput,
                    wheels: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Bus.Wheels)).userInput),
                    year: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Bus.Year)).userInput),
                    make: propertiesUserInput.First(p => p.property.Name == nameof(Bus.Make)).userInput,
                    doubleDecker: bool.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Bus.DoubleDecker)).userInput),
                    seatingCapacity: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Bus.SeatingCapacity)).userInput)
                );
            }
            catch
            {
                newVehicle = null;
            }
        }

        private static void AddCar(out Vehicle? newVehicle)
        {
            var properties = GetClassProperties<Car>();
            List<(string label, PropertyInfo property, string userInput)> propertiesUserInput = [];
            properties.ForEach(property =>
            {
                if (property.value.PropertyType.IsEnum && property.value.PropertyType == typeof(Car.TransmissionType))
                    propertiesUserInput.Add((property.label, property.value, ConsoleHelper.KeyboardConsoleSelection($"{property.label}:", Enum.GetValues<Car.TransmissionType>().Cast<Car.TransmissionType>().Select(x => (x.GetDisplayName(), x)).ToList(), ConsoleHelper.Directions.column).ToString()));
                else if (property.value.PropertyType.IsEnum && property.value.PropertyType == typeof(Car.DriveType))
                    propertiesUserInput.Add((property.label, property.value, ConsoleHelper.KeyboardConsoleSelection($"{property.label}:", Enum.GetValues<Car.DriveType>().Cast<Car.DriveType>().Select(x => (x.GetDisplayName(), x)).ToList(), ConsoleHelper.Directions.column).ToString()));
                else
                    propertiesUserInput.Add((property.label, property.value, ConsoleHelper.GetUserInput($"{property.label}: ")));
            }
            );

            try
            {
                newVehicle = new Car
                (
                    registrationNumber: propertiesUserInput.First(p => p.property.Name == nameof(Car.RegistrationNumber)).userInput.ToUpper(),
                    color: propertiesUserInput.First(p => p.property.Name == nameof(Car.Color)).userInput,
                    wheels: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Car.Wheels)).userInput),
                    year: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Car.Year)).userInput),
                    make: propertiesUserInput.First(p => p.property.Name == nameof(Car.Make)).userInput,
                    transmission: Enum.Parse<Car.TransmissionType>(propertiesUserInput.First(p => p.property.Name == nameof(Car.Transmission)).userInput, ignoreCase: true),
                    drive: Enum.Parse<Car.DriveType>(propertiesUserInput.First(p => p.property.Name == nameof(Car.Drive)).userInput, ignoreCase: true)
                );
            }
            catch 
            {
                newVehicle = null;
            }
        }

        private static void AddMotorcycle(out Vehicle? newVehicle)
        {
            var properties = GetClassProperties<Motorcycle>();
            List<(string label, PropertyInfo property, string userInput)> propertiesUserInput = [];
            properties.ForEach(property => propertiesUserInput.Add((property.label, property.value, ConsoleHelper.GetUserInput($"{property.label}: "))));

            try
            {
                newVehicle = new Motorcycle
                (
                    registrationNumber: propertiesUserInput.First(p => p.property.Name == nameof(Motorcycle.RegistrationNumber)).userInput.ToUpper(),
                    color: propertiesUserInput.First(p => p.property.Name == nameof(Motorcycle.Color)).userInput,
                    wheels: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Motorcycle.Wheels)).userInput),
                    year: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Motorcycle.Year)).userInput),
                    make: propertiesUserInput.First(p => p.property.Name == nameof(Motorcycle.Make)).userInput,
                    hasSidecar: bool.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Motorcycle.HasSidecar)).userInput),
                    engineDisplacement: int.Parse(propertiesUserInput.First(p => p.property.Name == nameof(Motorcycle.EngineDisplacement)).userInput)
                );
            }
            catch
            {
                newVehicle = null;
            }
        }
    }
}
