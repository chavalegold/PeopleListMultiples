using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PeopleListMultiples.web.Models;
using PeopleListMultiples.Data;

namespace PeopleListMultiples.web.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString = @"Data Source=.\sqlexpress;Initial Catalog=FurnitureStore;Integrated Security=true;TrustServerCertificate=true;";


        public IActionResult Index()
        {
            var pr = new PeopleRepository(_connectionString);

            var vm = new PeopleViewModel
            {
                People = pr.GetAllPeople()
            };
            if (TempData["message"] != null)
            {
                vm.Message = (string)TempData["message"];
            }

            return View(vm);
        }

        public IActionResult ShowAddPeople()
        {
            return View(new AddPeopleViewModel
            {
                Count = 0
            });
        }

        [HttpPost]
        public IActionResult AddPeople(List<Person> people)
        {
            var pr = new PeopleRepository(_connectionString);

            pr.AddMultiplePeople(people);

            TempData["message"] = $"{people.Count} People added successfully.";


            return Redirect("/home/index");
        }

        [HttpPost]
        public IActionResult DeletePeople(List<int> ids)
        {

            var pr = new PeopleRepository(_connectionString);
            pr.DeleteMultiplePeople(ids);

            TempData["message"] = $"{ids.Count} People deleted successfully.";


            return Redirect("/home/index");
        }
    }
}
