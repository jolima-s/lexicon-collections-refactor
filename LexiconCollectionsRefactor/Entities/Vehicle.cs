using LexiconCollectionsRefactor.Entities.Vehicles;
using LexiconCollectionsRefactor.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LexiconCollectionsRefactor.Entities
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(Car), "car")]
    [JsonDerivedType(typeof(Motorcycle), "motorcycle")]
    [JsonDerivedType(typeof(Bus), "bus")]
    [JsonDerivedType(typeof(Airplane), "airplane")]
    [JsonDerivedType(typeof(Boat), "boat")]
    public abstract class Vehicle
    {
        [Display(Name = "Registration number")]
        public string RegistrationNumber 
        { 
            get;
            protected set
            {
                field = !string.IsNullOrWhiteSpace(value) 
                    ? value.ToUpper() 
                    : throw new ArgumentNullException(nameof(value), "Registration number cannot be null or empty.");
            }
        }
        [Display(Name = "Color")]
        public string Color 
        { 
            get;
            protected set
            { 
                field = !string.IsNullOrWhiteSpace(value)
                    ? value.ToTitleCase()
                    : throw new ArgumentNullException(nameof(value), "Color cannot be null or empty.");
            }
        }
        [Display(Name = "Number of wheels")]
        public int Wheels
        {
            get;
            protected set
            {
                field = value >= 0
                    ? value
                    : throw new ArgumentOutOfRangeException(nameof(value), "Number of wheels must be greater than zero.");
            }
        }
        [Display(Name = "Year of manufacture")]
        public int Year 
        { 
            get; 
            protected set
            {
                field = value > 0
                    ? value
                    : throw new ArgumentOutOfRangeException(nameof(value), "Year of manufacture must be greater than zero.");
            }
        }
        [Display(Name = "Make")]
        public string Make 
        { 
            get; 
            protected set
            {
                field = !string.IsNullOrWhiteSpace(value)
                    ? value.ToTitleCase()
                    : throw new ArgumentNullException(nameof(value), "Make cannot be null or empty.");
            }
        }

        protected Vehicle(string registrationNumber, string color, int wheels, int year, string make)
        {
            RegistrationNumber = registrationNumber;
            Color = color;
            Wheels = wheels;
            Year = year;
            Make = make;
        }

        public abstract override string ToString();
    }
}
