using System;
using System.Linq;
using System.Web.Mvc;
using LifeLine.Models;

namespace LifeLinePakistan.Controllers
{
    public class DonorController : Controller
    {
        LifeLineDataContext db = new LifeLineDataContext();

        // GET: /Donor/Index   → list / search donors
        public ActionResult Index(string bloodGroup, string city, bool availableOnly = false)
        {
            // LINQ query against in-memory list returned by DataContext
            // (Lab 11 style: var result = from d in db.Donors where ... select d;)
            var query = db.Donors.AsQueryable();

            if (!string.IsNullOrEmpty(bloodGroup))
                query = query.Where(d => d.BloodGroup == bloodGroup);

            if (!string.IsNullOrEmpty(city))
                query = query.Where(d => d.City == city);

            if (availableOnly)
                query = query.Where(d => d.IsAvailable);

            var donors = query.OrderBy(d => d.FullName).ToList();

            ViewBag.SelectedBloodGroup = bloodGroup;
            ViewBag.SelectedCity = city;
            ViewBag.AvailableOnly = availableOnly;
            ViewBag.BloodGroups = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            ViewBag.Cities = db.Donors.Select(d => d.City).Distinct().OrderBy(c => c).ToList();

            return View(donors);
        }

        // GET: /Donor/Register
        public ActionResult Register()
        {
            return View(new Donor { TotalDonations = 0, IsAvailable = true });
        }

        // POST: /Donor/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(Donor donor)
        {
            // Server-side validation (mirrors the client-side JS validation
            // taught in Lab 5/6, now enforced again on the server)
            if (string.IsNullOrWhiteSpace(donor.FullName) || donor.FullName.Trim().Length < 3)
                ModelState.AddModelError("FullName", "Please enter your full name (min 3 characters).");

            int age = DateTime.Now.Year - donor.DateOfBirth.Year;
            if (DateTime.Now.DayOfYear < donor.DateOfBirth.DayOfYear) age--;
            if (age < 18 || age > 60)
                ModelState.AddModelError("DateOfBirth", "Donor must be between 18 and 60 years old.");

            if (donor.Weight < 50)
                ModelState.AddModelError("Weight", "Minimum weight for donation is 50 kg.");

            if (ModelState.IsValid)
            {
                donor.IsAvailable = true;
                donor.TotalDonations = donor.TotalDonations; // keep whatever was entered
                db.InsertDonor(donor);

                TempData["SuccessMessage"] = "Registration successful! Welcome to LifeLine Pakistan, " + donor.FullName + ".";
                return RedirectToAction("Index");
            }

            return View(donor);
        }

        // GET: /Donor/Details/5
        public ActionResult Details(int id)
        {
            var donor = db.GetDonorById(id);
            if (donor == null) return HttpNotFound();
            return View(donor);
        }

        // POST: /Donor/ToggleAvailability/5  (AJAX-friendly)
        [HttpPost]
        public ActionResult ToggleAvailability(int id, bool isAvailable)
        {
            db.UpdateDonorAvailability(id, isAvailable);
            return Json(new { success = true });
        }
    }
}
