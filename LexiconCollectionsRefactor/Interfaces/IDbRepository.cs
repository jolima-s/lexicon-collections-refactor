namespace LexiconCollectionsRefactor.Interfaces
{
    public interface IDbRepository<T> : IRepository<T>
    {
        public void Add(T item);
        public void Remove(T item);
        public T? Find(string id);
    }
}
