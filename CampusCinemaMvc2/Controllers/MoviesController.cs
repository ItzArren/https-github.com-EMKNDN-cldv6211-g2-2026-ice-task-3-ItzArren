using CampusCinemaMvc2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CampusCinemaMvc2.Controllers
{
    public class MoviesController : Controller
    {
        private readonly CinemaContext _context;

        public MoviesController(CinemaContext context)
        {
            _context = context;
        }

        // INDEX (WITH SEARCH)
        public async Task<IActionResult> Index(string searchString)
        {
            var movies = _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Hall)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                movies = movies.Where(m => m.Title.Contains(searchString));
            }

            return View(await movies.ToListAsync());
        }

        // DETAILS
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Hall)
                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            ViewBag.GenreId = new SelectList(_context.Genres, "GenreId", "GenreName");
            ViewBag.HallId = new SelectList(_context.Halls, "HallId", "HallName");

            return View();
        }

        // CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.GenreId = new SelectList(_context.Genres, "GenreId", "GenreName", movie.GenreId);
            ViewBag.HallId = new SelectList(_context.Halls, "HallId", "HallName", movie.HallId);

            return View(movie);
        }

        // EDIT (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            ViewBag.GenreId = new SelectList(_context.Genres, "GenreId", "GenreName", movie.GenreId);
            ViewBag.HallId = new SelectList(_context.Halls, "HallId", "HallName", movie.HallId);

            return View(movie);
        }

        // EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.MovieId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.MovieId))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.GenreId = new SelectList(_context.Genres, "GenreId", "GenreName", movie.GenreId);
            ViewBag.HallId = new SelectList(_context.Halls, "HallId", "HallName", movie.HallId);

            return View(movie);
        }

        // DELETE
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Hall)
                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.MovieId == id);
        }

        // REPORT
        public async Task<IActionResult> Report()
        {
            var report = _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Hall);

            return View(await report.ToListAsync());
        }
    }
}