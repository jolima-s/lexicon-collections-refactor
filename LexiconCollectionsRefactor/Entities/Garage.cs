using System.Collections;
using LexiconCollectionsRefactor.Interfaces;

namespace LexiconCollectionsRefactor.Entities
{
    public class Garage<T> : IEnumerable<T>, IGarage<T> where T : Vehicle
    {
        private readonly T?[] _vehicles;
        public string Name { get; }
        public int Capacity { get; }
        public int VehiclesCount() => _vehicles == null ? 0 : _vehicles.Count(v => v != null);

        public Garage(string name, int capacity)
        {
            Name = name;
            Capacity = capacity;
            _vehicles = new T[capacity];
        }

        public IEnumerator<T> GetEnumerator() => _vehicles.OfType<T>().GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public bool Add(T vehicle)
        {
            throw new NotImplementedException();
        }

        public bool Remove(string registrationNumber) { throw new NotImplementedException(); }

        public T? Find(string registrationNumber) { throw new NotImplementedException(); }
    }
}
