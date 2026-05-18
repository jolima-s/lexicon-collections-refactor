namespace LexiconCollectionsRefactor.Interfaces
{
    public interface IGarageHandler<T>
    {
        public void Create(string name, int capacity);
        public bool ParkVehicle(T vehicle);
        public bool RemoveVehicle(string registrationNumber);
        public IEnumerable<T> GetAll();
        public IEnumerable<T> GetByType(Type type);
        public IEnumerable<T> Filter();
        public void Populate();
        public bool Save();
    }
}
