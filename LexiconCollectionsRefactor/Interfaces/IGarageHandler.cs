using LexiconCollectionsRefactor.Entities;
using System.Reflection;

namespace LexiconCollectionsRefactor.Interfaces
{
    public interface IGarageHandler<T>
    {
        public void Create(string name, int capacity);
        public bool ParkVehicle(T vehicle);
        public bool RemoveVehicle(string registrationNumber);
        public IEnumerable<T> GetAll();
        public IEnumerable<T> GetByType(Type type);
        public T? GetByRegistrationNumber(string registrationNumber);
        public IEnumerable<T> Filter(List<(PropertyInfo property, string value)> filters);
        public void Populate();
        public bool Save();
    }
}
