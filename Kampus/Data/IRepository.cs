using System.Collections.Generic;

namespace Kampus
{
    // The only interface the pages use. The database team implements this for each record type.
    public interface IRepository<T> where T : class, IEntity
    {
        IList<T> GetAll();
        T GetById(int id);
        void Add(T item);
        void Update(T item);
        void Delete(int id);
    }
}
