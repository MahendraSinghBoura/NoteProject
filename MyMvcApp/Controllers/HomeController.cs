using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Service;
namespace MyMvcApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly INotesRepository _repo;
    public HomeController(ILogger<HomeController> logger, INotesRepository repo)
    {
        _logger = logger;
        _repo = repo;
    }

    public IActionResult Index()
    {
        var notes = _repo.GetAll();
        return View(notes);
    }
    [HttpPost]
    public IActionResult Create(Note note)
    {
        if (ModelState.IsValid)
        {
            _repo.Add(note);
            TempData["ToastMessage"] = "Note added successfully!";
            TempData["ToastType"] = "success";
            return RedirectToAction(nameof(Index));
        }

        TempData["ToastMessage"] = "Failed to add note!";
        TempData["ToastType"] = "error";
        var notes = _repo.GetAll();
        return View("Index", notes);
    }

    [HttpPost]
    public IActionResult Edit(Note note)
    {
        if (ModelState.IsValid)
        {
            _repo.Update(note);
            TempData["ToastMessage"] = "Note updated successfully!";
            TempData["ToastType"] = "info";
        }
        else
        {
            TempData["ToastMessage"] = "Failed to update note!";
            TempData["ToastType"] = "error";
        }

        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public IActionResult Delete(int id)
    {
        _repo.Delete(id);
        TempData["ToastMessage"] = "Note deleted successfully!";
        TempData["ToastType"] = "warning";
        return RedirectToAction(nameof(Index));
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
