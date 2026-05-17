using LexiconCollectionsRefactor.Entities;

namespace LexiconCollectionsRefactor.Interfaces
{
    public interface IGarage<T>
    {
        public int VehiclesCount();
        public bool Add(T vehicle);
        public bool Remove(string registrationNumber);
        public T? Find(string registrationNumber);
    }
}
