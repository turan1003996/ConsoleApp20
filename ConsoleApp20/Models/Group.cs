namespace ConsoleApp20.Models
{
    public class Group : BaseModel
    {
        public string Name { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public int Capacity { get; set; }

        public override string ToString()
        {
            return $"Id: {Id} | Name: {Name} | Subject: {Subject} | Capacity: {Capacity}";
        }
    }
}