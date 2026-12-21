using System;
using System.Collections.Generic;
using System.Linq;

namespace Kampus
{
    // Keeps records in memory, starting from the seed data. Lost when the app closes.
    public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly List<T> items;
        private int nextId = 1;

        public InMemoryRepository(IEnumerable<T> seed)
        {
            items = new List<T>(seed ?? new T[0]);
            foreach (T item in items)
            {
                if (item.Id == 0) item.Id = nextId++;
                else nextId = Math.Max(nextId, item.Id + 1);
            }
        }

        public IList<T> GetAll()
        {
            return items.ToList();
        }

        public T GetById(int id)
        {
            return items.FirstOrDefault(i => i.Id == id);
        }

        public void Add(T item)
        {
            item.Id = nextId++;
            items.Add(item);
        }

        public void Update(T item)
        {
            int index = items.FindIndex(i => i.Id == item.Id);
            if (index >= 0) items[index] = item;
        }

        public void Delete(int id)
        {
            items.RemoveAll(i => i.Id == id);
        }
    }
}
