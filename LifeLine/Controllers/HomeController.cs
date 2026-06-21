using LifeLine.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace LifeLine.Controllers
{
    public class HomeController : Controller
    {
        LifeLineDataContext db = new LifeLineDataContext();

        private static readonly Dictionary<string, string> CityToProvince =
            new Dictionary<string, string>
        {
            { "Karachi", "Sindh" }, { "Hyderabad", "Sindh" }, { "Sukkur", "Sindh" },
            { "Lahore", "Punjab" }, { "Multan", "Punjab" }, { "Faisalabad", "Punjab" },
            { "Rawalpindi", "Punjab" }, { "Gujranwala", "Punjab" }, { "Sialkot", "Punjab" },
            { "Bahawalpur", "Punjab" },
            { "Peshawar", "KPK" }, { "Abbottabad", "KPK" }, { "Mardan", "KPK" },
            { "Quetta", "Balochistan" }, { "Gwadar", "Balochistan" },
            { "Islamabad", "Islamabad" },
            { "Gilgit", "Gilgit-Baltistan" }, { "Skardu", "Gilgit-Baltistan" },
            { "Muzaffarabad", "AJK" }
        };

        public ActionResult Index()
        {
            var allDonors = db.Donors;
            int totalDonors = allDonors.Count();

            var stats = new HomeStats
            {
                TotalDonors = totalDonors,
                LivesSaved = allDonors.Sum(d => d.TotalDonations) * 3,
                CitiesCount = allDonors.Select(d => d.City).Distinct().Count(),
                UpcomingDrives = db.Drives.OrderBy(dr => dr.DriveDate).Take(3).ToList(),

                BloodGroupStats = allDonors
                    .GroupBy(d => d.BloodGroup)
                    .Select(g => new BloodGroupStat
                    {
                        BloodGroup = g.Key,
                        Count = g.Count(),
                        Percentage = totalDonors == 0 ? 0
                            : (int)System.Math.Round((double)g.Count() * 100 / totalDonors)
                    })
                    .OrderByDescending(s => s.Count)
                    .ToList(),


                ProvinceStats = allDonors
                    .GroupBy(d => CityToProvince.ContainsKey(d.City) ? CityToProvince[d.City] : "Other")
                    .Select(g => new ProvinceStat
                    {
                        Province = g.Key,
                        DonorCount = g.Count()
                    })
                    .OrderByDescending(s => s.DonorCount)
                    .ToList()
            };


            string[] allGroups = { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            foreach (var g in allGroups)
            {
                if (!stats.BloodGroupStats.Any(s => s.BloodGroup == g))
                    stats.BloodGroupStats.Add(new BloodGroupStat { BloodGroup = g, Count = 0, Percentage = 0 });
            }

            stats.BloodGroupStats = stats.BloodGroupStats
                .OrderBy(s => System.Array.IndexOf(allGroups, s.BloodGroup))
                .ToList();

            return View(stats);
        }

        public ActionResult About()
        {
            return View();
        }
    }

    public class HomeStats
    {
        public int TotalDonors { get; set; }
        public int LivesSaved { get; set; }
        public int CitiesCount { get; set; }
        public List<Drive> UpcomingDrives { get; set; }
        public List<BloodGroupStat> BloodGroupStats { get; set; }
        public List<ProvinceStat> ProvinceStats { get; set; }
    }

    public class BloodGroupStat
    {
        public string BloodGroup { get; set; }
        public int Count { get; set; }
        public int Percentage { get; set; }
    }

    public class ProvinceStat
    {
        public string Province { get; set; }
        public int DonorCount { get; set; }
    }
}
