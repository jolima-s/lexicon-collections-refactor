using System.ComponentModel.DataAnnotations;
using LexiconCollectionsRefactor.Helpers;

namespace LexiconCollectionsRefactor.Entities.Vehicles
{
    [Display(Name = "Motorcycle")]
    public class Motorcycle : Vehicle
    {
        [Display(Name = "Has sidecar")]
        public bool HasSidecar { get; }
        [Display(Name = "Engine displacement")]
        public int EngineDisplacement { get; }
        [Display(Name = "Fuel type")]
        public FuelType Fuel { get; }

        public Motorcycle(string registrationNumber, string color, int wheels, int year, string make, bool hasSidecar, int engineDisplacement, FuelType fuel)
            : base(registrationNumber, color, wheels, year, make)
        {
            HasSidecar = hasSidecar;
            EngineDisplacement = engineDisplacement;
            Fuel = fuel;
        }

        public override string ToString() =>
            $"{RegistrationNumber} is a {Color.ToLower()} {Wheels} wheel {GetType().GetDisplayName().ToLower()} made by {Make} in {Year}. It runs on {Fuel.GetDisplayName().ToLower()} and has an engine displacement of {EngineDisplacement} cc{(HasSidecar ? " and a sidecar" : string.Empty)}.";
    }
}
