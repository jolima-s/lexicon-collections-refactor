using System.ComponentModel.DataAnnotations;
using LexiconCollectionsRefactor.Helpers;

namespace LexiconCollectionsRefactor.Entities.Vehicles
{
    [Display(Name = "Boat")]
    public class Boat : Vehicle
    {
        [Display(Name = "Length (ft)")]
        public int Length { get; }
        [Display(Name = "Cabin count")]
        public int CabinCount { get; }
        [Display(Name = "Boat type")]
        public BoatType Type { get; }

        public enum BoatType
        {
            [Display(Name = "Sailboat")]
            Sailboat,
            [Display(Name = "Motorboat")]
            Motorboat,
            [Display(Name = "Yacht")]
            Yacht
        }

        public Boat(string registrationNumber, string color, int wheels, int year, string make, int length, int cabinCount, BoatType type)
            : base(registrationNumber, color, wheels, year, make)
        {
            Length = length;
            CabinCount = cabinCount;
            Type = type;
        }

        public override string ToString() =>
            $"{RegistrationNumber} is a {Color.ToLower()} {Type.GetDisplayName().ToLower()} made by {Make} in {Year}. It is {Length} ft long and has {CabinCount} {(CabinCount == 1 ? "cabin" : "cabins")}.";
    }
}
