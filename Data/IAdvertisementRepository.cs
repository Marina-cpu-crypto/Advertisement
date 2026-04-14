using Advertisement.Models;

namespace Advertisement.Data
{
    public interface IAdvertisementRepository
    {
        List<Orders> GetAll();
        Orders? TryGetById(int id);
    }
}
