using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Web.Models;
using NTierTodoApp.Business;
namespace NTierTodoApp.Controllers;

public class HomeController : Controller
{
    private readonly TaskService taskService;

    public HomeController(TaskService service)
    {
        taskService = service;
    }
    
    public IActionResult Index()
    {
        var tasks = taskService.GetTasks();
        return View(tasks);
    }
    [HttpPost]
    public IActionResult CompleteTask(int id)
    {
        taskService.CompleteTask(id);
        return RedirectToAction("Index");
    }
    [HttpPost]
    public IActionResult DeleteTask(int id)
    {
        taskService.DeleteTask(id);
        return RedirectToAction("Index");
    }


    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
