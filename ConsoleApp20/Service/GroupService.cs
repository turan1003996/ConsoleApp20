using ConsoleApp20.Models;

namespace ConsoleApp20.Service
{
    public class GroupService : BaseService<Group>
    {
        public GroupService(JsonFileStore<Group> store) : base(store)
        {
        }

        public List<Group> SearchByName(string name)
        {
            return Items
                .Where(g => g.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}