using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using LexiconCollectionsRefactor.Helpers;

namespace LexiconCollectionsRefactor.Entities.Vehicles
{
    [Display(Name = "Bus")]
    public class Bus : Vehicle
    {
        [Display(Name = "Is double-decker")]
        public bool DoubleDecker { get; }
        [Display(Name = "Seating capacity")]
        public int SeatingCapacity { get; }
        [Display(Name = "Fuel type")]
        public FuelType Fuel { get; }

        public Bus(string registrationNumber, string color, int wheels, int year, string make, bool doubleDecker, int seatingCapacity, FuelType fuel)
            : base(registrationNumber, color, wheels, year, make)
        {
            DoubleDecker = doubleDecker;
            SeatingCapacity = seatingCapacity;
            Fuel = fuel;
        }

        public override string ToString() =>
            $"{RegistrationNumber} is a {Color.ToLower()} {(DoubleDecker ? "double-decker" : "single-decker")} {GetType().GetDisplayName().ToLower()} with {Wheels} wheels, made by {Make} in {Year}. It has a seating capacity of {SeatingCapacity} and runs on {Fuel.GetDisplayName().ToLower()}.";
    }
}
