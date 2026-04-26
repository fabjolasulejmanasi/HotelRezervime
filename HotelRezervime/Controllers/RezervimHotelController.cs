using Microsoft.AspNetCore.Mvc;
using HotelRezervime.Models;

namespace HotelRezervime.Controllers
{
    public class RezervimHotelController : Controller
    {
        // GET: RezervimHotel/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: RezervimHotel/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RezervimHotel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Mesazh = "Rezervimi u krye me sukses!";
                ModelState.Clear(); // pastron fushat pas suksesi
                return View();
            }

            return View(model);
        }
    }
}


