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

        public Motorcycle(string registrationNumber, string color, int wheels, int year, string make, bool hasSidecar, int engineDisplacement)
            : base(registrationNumber, color, wheels, year, make)
        {
            HasSidecar = hasSidecar;
            EngineDisplacement = engineDisplacement;
        }

        public override string ToString() =>
            $"{RegistrationNumber} is a {Color.ToLower()} {Wheels} wheel {GetType().GetDisplayName().ToLower()} made by {Make} in {Year}. It has an engine displacement of {EngineDisplacement} cc{(HasSidecar ? " and a sidecar" : string.Empty)}.";
    }
}
