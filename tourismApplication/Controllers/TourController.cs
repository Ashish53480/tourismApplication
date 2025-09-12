using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tourismApplication.Models;

namespace tourismApplication.Controllers
{
    public class ToursController : Controller
    {
        private readonly AppDbContext _db;

        public ToursController(AppDbContext db)
        {
            _db = db;
        }


        public IActionResult Index()
        {
           
            var tours = _db.Tours
                           .AsNoTracking()
                           .ToList();
            return View(tours);
        }
        private object[] GetLocations() => new[]
{
    new { Name = "Sydney City Tour", PricePerDay = 120m, GroupLimit = 20, From = DateTime.Today,             To = DateTime.Today.AddMonths(3) },
    new { Name = "Blue Mountains",   PricePerDay = 150m, GroupLimit = 15, From = DateTime.Today.AddDays(7),  To = DateTime.Today.AddMonths(2) },
    new { Name = "Great Ocean Road", PricePerDay = 180m, GroupLimit = 25, From = DateTime.Today.AddDays(14), To = DateTime.Today.AddMonths(4) }
};

        public IActionResult Create()
        {
            ViewBag.Locations = GetLocations();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Tour tour)
        {
            if (tour.AvailableTo >= tour.AvailableFrom)
                tour.DurationDays = (int)(tour.AvailableTo - tour.AvailableFrom).TotalDays + 1;
            else
                ModelState.AddModelError(nameof(tour.AvailableTo), "End date must be on or after start date.");

            tour.Price = tour.DurationDays * tour.PeopleCount * tour.PricePerDay;
            if (string.IsNullOrWhiteSpace(tour.Title))
                ModelState.AddModelError(nameof(tour.Title), "Please choose a location.");

            if (!ModelState.IsValid)
            {
                // 👈 Refill the list before re-rendering the page
                ViewBag.Locations = GetLocations();
                return View(tour);
            }

            _db.Tours.Add(tour);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // Do the same for Edit actions if you use the planner there:
        public IActionResult Edit(int id)
        {
            var tour = _db.Tours.Find(id);
            if (tour == null) return NotFound();
            ViewBag.Locations = GetLocations();
            return View(tour);
        }

        [HttpPost]
        public IActionResult Edit(Tour tour)
        {
            if (tour.AvailableTo >= tour.AvailableFrom)
                tour.DurationDays = (int)(tour.AvailableTo - tour.AvailableFrom).TotalDays + 1;
            else
                ModelState.AddModelError(nameof(tour.AvailableTo), "End date must be on or after start date.");

            tour.Price = tour.DurationDays * tour.PeopleCount * tour.PricePerDay;

            if (string.IsNullOrWhiteSpace(tour.Title))
                ModelState.AddModelError(nameof(tour.Title), "Please choose a location.");

            if (!ModelState.IsValid)
            {
                ViewBag.Locations = GetLocations();
                return View(tour);   
            }

            _db.Update(tour);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));   
        }




        public IActionResult Details(int id)
        {
            var tour = _db.Tours
                          .AsNoTracking()
                          
                          .FirstOrDefault(t => t.TourId == id);
            return tour == null ? NotFound() : View(tour);
        }
        



        public IActionResult Delete(int id)
        {
            var tour = _db.Tours
                          .AsNoTracking()
                          .FirstOrDefault(t => t.TourId == id);
            return tour == null ? NotFound() : View(tour);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var tour = _db.Tours.Find(id);
            if (tour != null)
            {
                _db.Tours.Remove(tour);
                _db.SaveChanges();
            }
          
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}