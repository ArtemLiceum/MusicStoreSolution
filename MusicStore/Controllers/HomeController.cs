using Microsoft.AspNetCore.Mvc;
using MusicStore.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace MusicStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HomeController(ApplicationDbContext db) => _db = db;

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel
            {
                MusiciansCount = await _db.Musicians.CountAsync(),
                GroupsCount = await _db.Groups.CountAsync(),
                StylesCount = await _db.Styles.CountAsync(),
                CompositionsCount = await _db.Compositions.CountAsync(),
                DisksCount = await _db.Disks.CountAsync(),
                CustomersCount = await _db.Customers.CountAsync(),
                PurchasesCount = await _db.Purchases.CountAsync()
            };

            return View(vm);
        }
    }

    public class DashboardViewModel
    {
        public int MusiciansCount { get; set; }
        public int GroupsCount { get; set; }
        public int StylesCount { get; set; }
        public int CompositionsCount { get; set; }
        public int DisksCount { get; set; }
        public int CustomersCount { get; set; }
        public int PurchasesCount { get; set; }
    }
}
