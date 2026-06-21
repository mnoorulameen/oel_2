using System.Linq;
using System.Web.Mvc;
using LifeLine.Models;

namespace LifeLinePakistan.Controllers
{
    public class DriveController : Controller
    {
        LifeLineDataContext db = new LifeLineDataContext();

        // GET: /Drive/Index
        public ActionResult Index(string city)
        {
            var query = db.Drives.AsQueryable();

            if (!string.IsNullOrEmpty(city))
                query = query.Where(d => d.City == city);

            var drives = query.OrderBy(d => d.DriveDate).ToList();

            ViewBag.Cities = db.Drives.Select(d => d.City).Distinct().OrderBy(c => c).ToList();
            ViewBag.SelectedCity = city;

            return View(drives);
        }

        // POST: /Drive/RegisterForDrive/3
        [HttpPost]
        public ActionResult RegisterForDrive(int id)
        {
            db.IncrementDriveRegistration(id);
            return Json(new { success = true });
        }
    }
}
