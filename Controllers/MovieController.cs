using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission07.Data;
using Mission07.Models;

namespace Mission07.Controllers;

public class MovieController : Controller
{
    private readonly MovieCollectionDbContext _context;

    public MovieController(MovieCollectionDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// List all movies in the collection (Bootstrap table).
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
        var movies = _context.Movies
            .OrderBy(m => m.Title)
            .Include(m => m.Category)
            .ToList();
        return View(movies);
    }

    [HttpGet]
    public IActionResult Add()
    {
        ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "CategoryId", "Name");
        return View(new Movie { Title = "" });
    }

    [HttpPost]
    public IActionResult Add(Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Movie added to the collection successfully!";
            return RedirectToAction("Index");
        }

        ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "CategoryId", "Name", movie.CategoryId);
        return View(movie);
    }

    /// <summary>
    /// Show edit form for a movie.
    /// </summary>
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var movie = _context.Movies.Find(id);
        if (movie == null)
            return NotFound();
        ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "CategoryId", "Name", movie.CategoryId);
        return View(movie);
    }

    [HttpPost]
    public IActionResult Edit(Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Update(movie);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Movie updated successfully!";
            return RedirectToAction("Index");
        }
        ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "CategoryId", "Name", movie.CategoryId);
        return View(movie);
    }

    /// <summary>
    /// Show delete confirmation for a movie.
    /// </summary>
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var movie = _context.Movies.Include(m => m.Category).FirstOrDefault(m => m.MovieId == id);
        if (movie == null)
            return NotFound();
        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var movie = _context.Movies.Find(id);
        if (movie == null)
            return NotFound();
        _context.Movies.Remove(movie);
        _context.SaveChanges();
        TempData["SuccessMessage"] = "Movie removed from the collection.";
        return RedirectToAction("Index");
    }
}
