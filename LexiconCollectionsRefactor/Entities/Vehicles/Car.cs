using System.ComponentModel.DataAnnotations;
using LexiconCollectionsRefactor.Helpers;

namespace LexiconCollectionsRefactor.Entities.Vehicles
{
    [Display(Name = "Car")]
    public class Car : Vehicle
    {
        [Display(Name = "Transmission")]
        public TransmissionType Transmission { get; }
        [Display(Name = "Drive")]
        public DriveType Drive { get; }
        [Display(Name = "Fuel")]
        public FuelType Fuel { get; }

        public enum TransmissionType
        {
            [Display(Name = "Manual")]
            Manual,
            [Display(Name = "Automatic")]
            Automatic
        }

        public enum DriveType
        {
            [Display(Name = "Front wheel drive")]
            FrontWheelDrive,
            [Display(Name = "Rear wheel drive")]
            RearWheelDrive,
            [Display(Name = "All wheel drive")]
            AllWheelDrive
        }

        public Car(string registrationNumber, string color, int wheels, int year, string make, TransmissionType transmission, DriveType drive, FuelType fuel)
            : base(registrationNumber, color, wheels, year, make)
        {
            Transmission = transmission;
            Drive = drive;
            Fuel = fuel;
        }

        public override string ToString() =>
            $"{RegistrationNumber} is a {Color.ToLower()} {Wheels} wheel {Transmission.GetDisplayName().ToLower()} {GetType().GetDisplayName().ToLower()} made by {Make} in {Year}. It has {Drive.GetDisplayName().ToLower()} and runs on {Fuel.GetDisplayName().ToLower()}.";
    }
}
