namespace Advertisement.Models
{
    public class User
    {
        public User(string name, string surName, string thirdName, string number, string type, string date)
        {
            Name = name;
            SurName = surName;
            ThirdName = thirdName;
            Number = number;
            Type = type;
            Date = date;
        }

        public string Name {  get; set; }
        public string SurName { get; set; }
        public string ThirdName { get; set; }
        public string Number { get; set; }
        public string Type { get; set; }
        public string Date {  get; set; }

    }
}
