using System;
using System.Collections.Generic;
using System.Text;

namespace LexiconCollectionsRefactor.Interfaces
{
    public interface IRepository<T>
    {
        public IEnumerable<T> GetAll();
        public bool Save(IEnumerable<T> items);
    }
}