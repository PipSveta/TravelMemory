using System;
using System.Collections.Generic;
using System.Web.Mvc;
using TravelMemory.Data;
using TravelMemory.Models;

namespace TravelMemory.Controllers
{
    public class CountriesController : Controller
    {
        public ActionResult Index()
        {
            var model = new CountriesIndexViewModel();

            using (var repo = new TravelArchiveRepository())
            {
                string errorMessage;
                model.IsConnected = repo.CanConnect(out errorMessage);
                model.ConnectionError = errorMessage;

                if (model.IsConnected)
                {
                    try
                    {
                        model.Countries = repo.GetCountriesWithCities();
                    }
                    catch (Exception ex)
                    {
                        model.IsConnected = false;
                        model.ConnectionError = ex.Message;
                    }
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string name, string isoCode)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["ErrorMessage"] = "Country name is required.";
                return RedirectToAction("Index");
            }

            using (var repo = new TravelArchiveRepository())
            {
                try
                {
                    repo.AddCountry(name, isoCode);
                    TempData["StatusMessage"] = "Country saved to Neon.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }

            return RedirectToAction("Index");
        }
    }

    public class CountriesIndexViewModel
    {
        public bool IsConnected { get; set; }
        public string ConnectionError { get; set; }
        public List<Country> Countries { get; set; } = new List<Country>();
    }
}