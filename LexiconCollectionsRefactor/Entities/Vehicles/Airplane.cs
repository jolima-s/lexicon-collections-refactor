using System.ComponentModel.DataAnnotations;
using LexiconCollectionsRefactor.Helpers;

namespace LexiconCollectionsRefactor.Entities.Vehicles
{
    [Display(Name = "Airplane")]
    public class Airplane : Vehicle
    {
        [Display(Name = "Propulsion type")]
        public PropulsionType Propulsion { get; }
        [Display(Name = "Engine count")]
        public int EngineCount { get; }

        public enum PropulsionType
        {
            [Display(Name = "Jet")]
            Jet,
            [Display(Name = "Propeller")]
            Propeller
        }

        public Airplane(string registrationNumber, string color, int wheels, int year, string make, PropulsionType propulsion, int engineCount)
            : base(registrationNumber, color, wheels, year, make)
        {
            Propulsion = propulsion;
            EngineCount = engineCount;
        }

        public override string ToString() =>
            $"{RegistrationNumber} is a {Color.ToLower()} {Wheels} wheel {GetType().GetDisplayName().ToLower()} made by {Make} in {Year}. It has {EngineCount} {(EngineCount == 1 ? "engine" : "engines")} with {Propulsion.GetDisplayName().ToLower()} propulsion.";
    }
}
