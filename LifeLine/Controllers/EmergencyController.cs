using System.Linq;
using System.Web.Mvc;
using LifeLine.Models;

namespace LifeLinePakistan.Controllers
{
    public class EmergencyController : Controller
    {
        LifeLineDataContext db = new LifeLineDataContext();

        // GET: /Emergency/Index
        public ActionResult Index()
        {
            ViewBag.BloodGroups = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            ViewBag.Cities = db.Donors.Select(d => d.City).Distinct().OrderBy(c => c).ToList();
            return View(new EmergencyRequest());
        }

        // POST: /Emergency/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(EmergencyRequest request)
        {
            ViewBag.BloodGroups = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            ViewBag.Cities = db.Donors.Select(d => d.City).Distinct().OrderBy(c => c).ToList();

            if (ModelState.IsValid)
            {
                db.InsertEmergencyRequest(request);

                // LINQ query: find matching available donors to display results
                var matches = db.Donors
                    .Where(d => d.BloodGroup == request.BloodGroup
                             && d.City == request.City
                             && d.IsAvailable)
                    .ToList();

                ViewBag.MatchedDonors = matches;
                ViewBag.RequestSubmitted = true;
            }

            return View(request);
        }

        // AJAX live search while filling the form (used by JS on change events)
        [HttpGet]
        public ActionResult MatchingDonors(string bloodGroup, string city)
        {
            var matches = db.Donors
                .Where(d => (string.IsNullOrEmpty(bloodGroup) || d.BloodGroup == bloodGroup)
                         && (string.IsNullOrEmpty(city) || d.City == city)
                         && d.IsAvailable)
                .Select(d => new { d.FullName, d.BloodGroup, d.City, d.Phone, d.TotalDonations })
                .ToList();

            return Json(matches, JsonRequestBehavior.AllowGet);
        }
    }
}
