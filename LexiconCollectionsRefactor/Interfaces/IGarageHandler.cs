namespace LexiconCollectionsRefactor.Interfaces
{
    public interface IGarageHandler<T>
    {
        public void Create(int capacity);
        public bool ParkVehicle(T vehicle);
        public bool RemoveVehicle(string registrationNumber);
        public IEnumerable<T> GetAll();
        public IEnumerable<T> GetByType();
        public IEnumerable<T> Filter();
        public string? SaveToFile(string path);
        public string? LoadFromFile(string path);
        public void Populate();
    }
}
