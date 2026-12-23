using ConsoleApp20.Models;

namespace ConsoleApp20.Service
{
    public abstract class BaseService<T> where T : BaseModel
    {
        protected readonly JsonFileStore<T> Store;
        protected readonly List<T> Items;

        protected BaseService(JsonFileStore<T> store)
        {
            Store = store;
            Items = Store.Load();
        }

        public List<T> GetAll() => Items.ToList();

        public T? GetById(int id) => Items.FirstOrDefault(x => x.Id == id);

        public virtual void Add(T item)
        {
            if (item.Id <= 0)
            {
                item.Id = Items.Count == 0 ? 1 : Items.Max(x => x.Id) + 1;
            }
            else if (Items.Any(x => x.Id == item.Id))
            {
                throw new InvalidOperationException($"Id={item.Id} artiq movcuddur.");
            }

            Items.Add(item);
            Store.Save(Items);
        }

        public virtual bool DeleteById(int id)
        {
            T? target = Items.FirstOrDefault(x => x.Id == id);
            if (target == null)
                return false;

            Items.Remove(target);
            Store.Save(Items);
            return true;
        }
    }
}