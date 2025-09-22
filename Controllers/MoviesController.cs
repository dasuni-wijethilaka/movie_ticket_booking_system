using Microsoft.AspNetCore.Mvc;
using MovieTheaterBooking.Models;
using MovieTheaterBooking.Services;

namespace MovieTheaterBooking.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieService _movieService;

        public MoviesController(MovieService movieService)
        {
            _movieService = movieService;
        }

        public IActionResult Index()
        {
            var movies = _movieService.GetAllMovies();
            return View(movies);
        }

        public IActionResult Details(int id)
        {
            var movie = _movieService.GetMovieById(id);
            if (movie == null) return NotFound();

            var showtimes = _movieService.GetShowtimesForMovie(id);
            ViewBag.Showtimes = showtimes;
            
            return View(movie);
        }

        [HttpGet]
        public IActionResult Book(int showtimeId)
        {
            var showtime = _movieService.GetShowtimeById(showtimeId);
            if (showtime == null) return NotFound();

            var movie = _movieService.GetMovieById(showtime.MovieId);
            ViewBag.Movie = movie;
            ViewBag.Showtime = showtime;

            return View(new Booking { ShowtimeId = showtimeId });
        }

        [HttpPost]
        public IActionResult Book(Booking booking)
        {
            if (ModelState.IsValid)
            {
                var showtime = _movieService.GetShowtimeById(booking.ShowtimeId);
                if (showtime != null)
                {
                    var movie = _movieService.GetMovieById(showtime.MovieId);
                    booking.TotalPrice = booking.NumberOfSeats * (movie?.Price ?? 0);

                    if (_movieService.BookTickets(booking))
                    {
                        TempData["Success"] = "Booking confirmed!";
                        return RedirectToAction("Confirmation", new { id = booking.Id });
                    }
                    else
                    {
                        TempData["Error"] = "Not enough seats available.";
                    }
                }
            }

            // Reload data for the view
            var showtimeData = _movieService.GetShowtimeById(booking.ShowtimeId);
            ViewBag.Movie = _movieService.GetMovieById(showtimeData?.MovieId ?? 0);
            ViewBag.Showtime = showtimeData;
            
            return View(booking);
        }

        public IActionResult Confirmation(int id)
        {
            TempData.Keep("Success");
            return View();
        }
    }
}