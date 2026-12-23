using ConsoleApp20.Models;
using ConsoleApp20.Service;

namespace ConsoleApp20.Database
{
    public class AcademyDb
    {
        public GroupService Groups { get; }

        public AcademyDb(string? dbDirectory = null)
        {
            string baseDir = dbDirectory ?? Path.Combine(AppContext.BaseDirectory, "Database");
            string groupsFile = Path.Combine(baseDir, "Groups.json");

            var groupStore = new JsonFileStore<Group>(groupsFile);
            Groups = new GroupService(groupStore);
        }
    }
}