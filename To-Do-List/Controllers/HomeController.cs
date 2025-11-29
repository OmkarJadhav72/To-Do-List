using Microsoft.AspNetCore.Mvc;
using System;
using To_Do_List.Data;
using To_Do_List.Models;

namespace To_Do_List.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ViewList()
        {
            // Fetch all to-do lists from the database
            var lists = _context.Lists.ToList();
            return View(lists);
        }

        public IActionResult AddList()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(List list)
        {
            if (ModelState.IsValid)
            {
                _context.Lists.Add(list);
                _context.SaveChanges();
                return RedirectToAction("ViewList");
            }
            return View("AddList");
        }
    }
}
