using LexiconCollectionsRefactor.Entities;
using LexiconCollectionsRefactor.Interfaces;
using System.Collections.Immutable;
using System.Reflection;

namespace LexiconCollectionsRefactor.Services
{
    public class GarageHandler : IGarageHandler<Vehicle>
    {
        private Garage<Vehicle>? _garage;
        private IRepository<Vehicle> _repository = new FileRepository<Vehicle>();

        public void Create(string name, int capacity) 
            => _garage = new Garage<Vehicle>(name, capacity);

        public IEnumerable<Vehicle> GetAll() =>
            _garage != null ? _garage.ToList() : Enumerable.Empty<Vehicle>();

        public IEnumerable<Vehicle> GetByType(Type type) => 
            _garage != null ? _garage.Where(v => v.GetType() == type) : Enumerable.Empty<Vehicle>();

        public Vehicle? GetByRegistrationNumber(string registrationNumber) =>
            _garage != null ? _garage.Find(registrationNumber) : null;

        public IEnumerable<Vehicle> Filter(List<(PropertyInfo property, string value)> filters)
        {
            if (_garage != null && filters != null && filters.Count > 0)
            {
                var result = _garage.ToImmutableList()
                .Where(vehicle =>
                    filters.Any(filter =>
                    {
                        var value = filter.property.GetValue(vehicle)?.ToString();

                        return value != null &&
                               value.Equals(filter.value, StringComparison.OrdinalIgnoreCase);
                    }))
                .Distinct().ToList();

                return result;
            }
            
            return Enumerable.Empty<Vehicle>();
        }

        public void Populate()
        {
            if (_garage != null)
            { 
                var items = _repository.GetAll();
                
                foreach (Vehicle vehicle in items)
                    _garage.Add(vehicle);
            }
        }

        public bool ParkVehicle(Vehicle vehicle) =>
            _garage != null && _garage.Add(vehicle);

        public bool RemoveVehicle(string registrationNumber) =>
            _garage != null && _garage.Remove(registrationNumber);

        public bool Save() =>
            _garage != null && _repository.Save(_garage.ToList());
    }
}
