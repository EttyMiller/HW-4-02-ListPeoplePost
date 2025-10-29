using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HW_4_02_ListPeoplePost.Web.Models;
using HW_4_02_ListPeoplePost.Data;

namespace HW_4_02_ListPeoplePost.Web.Controllers;

public class HomeController : Controller
{
    private readonly string _connectionString = "Data Source=.\\sqlexpress;Initial Catalog=People&Cars;Integrated Security=True;TrustServerCertificate=true;";

    public IActionResult Index()
    {
        var db = new PeopleDb(_connectionString);
        var vm = new IndexViewModel();
        vm.People = db.GetAll();
        if (TempData["message"] != null)
        {
            vm.Message = (string)TempData["message"];
        }

        return View(vm);
    }

    public IActionResult AddPeople()
    {
        return View();
    }

    [HttpPost]
    public IActionResult AddPeople(List<Person> people)
    {
        var db = new PeopleDb(_connectionString);
        foreach (Person p in people)
        {
            if (p.FirstName == null || p.LastName == null)
            {
                people.Remove(p);
            }
        }

        if(people.Count == 0)
        {
            return Redirect("/");
        }

        db.AddMultiple(people);
        TempData["message"] = $"{people.Count} added succesfully";
        return Redirect("/");
    }

    [HttpPost]
    public IActionResult DeleteAll(List<int> ids)
    {
        var db = new PeopleDb(_connectionString);
        db.DeleteMultiple(ids);
        return Redirect("/");
    }
}
