namespace Advertisement.Models
{
    public class Orders
    {
        public Orders(int id, string name, int cost, string description="")
        {
            Id = id;
            Name = name;
            Cost = cost;
            Description = description;
        }

        public int Id { get;}
        public string Name {  get; set; }
        public int Cost { get; set; }
        public string Description { get; set; }
        public List<string> Status = new List<string>() { "Принят", "В процессе", "Выполнен" };
        public int stid = 0;

    }
}
