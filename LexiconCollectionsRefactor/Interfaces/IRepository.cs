using System;
using System.Collections.Generic;
using System.Text;

namespace LexiconCollectionsRefactor.Interfaces
{
    public interface IRepository<T>
    {
        public IEnumerable<T> GetAll();
        public T? Find(string arg);
        public void Add(T item);
        public void Remove(T item);
        public void Save();
    }
}