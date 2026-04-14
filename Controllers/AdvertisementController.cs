using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Advertisement.Data;
using Advertisement.Models;

namespace Advertisement.Controllers
{
    public class AdvertisementController : Controller
    {
        IAdvertisementRepository _advertisementRepository;

        public AdvertisementController(IAdvertisementRepository adRep)
        {
            _advertisementRepository = adRep;
        }

        public IActionResult Index()
        {
            var orders = _advertisementRepository.GetAll();
            return View(orders);
        }
        public IActionResult ChangeStatus(int id)
        {
            var currentOrder = _advertisementRepository.TryGetById(id);
            if (currentOrder.stid<2)
            {
                currentOrder.stid++;
            }
            else currentOrder.stid=0;

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Order()
        {
            var orders = _advertisementRepository.GetAll();
            return View(orders);
        }
    }
}
