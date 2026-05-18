using LexiconCollectionsRefactor.Interfaces;

namespace LexiconCollectionsRefactor.Services
{
    public class DbRepository<T> : IRepository<T>
    {
        private readonly IEnumerable<T>? _items;

        public void Add(T item)
        {
            throw new NotImplementedException();
        }

        public T? Find()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<T> GetAll()
        {
            throw new NotImplementedException();
        }

        public void Remove(T item)
        {
            throw new NotImplementedException();
        }

        public void Save()
        {
            throw new NotImplementedException();
        }
    }
}
