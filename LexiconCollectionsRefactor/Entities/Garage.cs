using LexiconCollectionsRefactor.Interfaces;
using LexiconCollectionsRefactor.Services;
using System.Collections;

namespace LexiconCollectionsRefactor.Entities
{
    public class Garage<T> : IEnumerable<T>, IGarage<T> where T : Vehicle
    {
        private T?[] _vehicles;
        public string Name { get; }
        public int Capacity { get; }

        public Garage(string name, int capacity)
        {
            Name = name;
            Capacity = capacity;
            _vehicles = new T[capacity];
        }
        public IEnumerator<T> GetEnumerator() => _vehicles.OfType<T>().GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public int VehicleCount() => _vehicles == null ? 0 : _vehicles.Count(v => v != null);

        public bool Add(T vehicle)
        {
            if (VehicleCount() >= Capacity || Find(vehicle.RegistrationNumber) != null) 
                return false;

            int index = Array.FindIndex(_vehicles, v => v == null);
            if (index >= 0)
            {
                _vehicles[index] = vehicle;
                return true;
            }
            return false;
        }

        public bool Remove(string registrationNumber)
        {
            int index = Array.FindIndex(_vehicles, v => v != null && v.RegistrationNumber == registrationNumber.ToUpper());
            if (index >= 0)
            {
                _vehicles[index] = null;
                return true;
            }
            return false;
        }

        public T? Find(string registrationNumber) 
        {
            return _vehicles.SingleOrDefault(v => v != null && v.RegistrationNumber == registrationNumber.ToUpper());
        }
    }
}
