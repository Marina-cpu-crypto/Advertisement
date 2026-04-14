using Advertisement.Models;

namespace Advertisement.Data
{
    public class AdvertisementRepositoryInMemory : IAdvertisementRepository
    {
        private static List<Orders> orders = new List<Orders>()
        {
            new Orders(0, "Пирожок", 50,  "с котятами"),
            new Orders(1, "Пирожок", 51,  "He с котятами"),
            new Orders(2, "Пирожок", 52,  "с котятами 2")
        };

        public List<Orders> GetAll()
        {
            return orders;
        }
        public Orders? TryGetById(int id)
        {
            return orders.FirstOrDefault(order => order.Id == id);
        }
    }
}
