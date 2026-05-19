using LexiconCollectionsRefactor.Interfaces;

namespace LexiconCollectionsRefactor.Services
{
    public class DbRepository<T> : IDbRepository<T>
    {
        private IEnumerable<T>? _items;

        public void Add(T item)
        {
            throw new NotImplementedException();
        }

        public T? Find(string id)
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

        public bool Save(IEnumerable<T> items)
        {
            throw new NotImplementedException();
        }
    }
}
