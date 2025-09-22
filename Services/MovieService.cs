using MovieTheaterBooking.Models;

namespace MovieTheaterBooking.Services
{
    public class MovieService
    {
        private readonly List<Movie> _movies;
        private readonly List<Showtime> _showtimes;
        private readonly List<Booking> _bookings;

        public MovieService()
        {
            _movies = GetSampleMovies();
            _showtimes = GetSampleShowtimes();
            _bookings = new List<Booking>();
        }

        public List<Movie> GetAllMovies() => _movies;
        
        public Movie? GetMovieById(int id) => _movies.FirstOrDefault(m => m.Id == id);
        
        public List<Showtime> GetShowtimesForMovie(int movieId) => 
            _showtimes.Where(s => s.MovieId == movieId).ToList();
        
        public Showtime? GetShowtimeById(int id) => _showtimes.FirstOrDefault(s => s.Id == id);
        
        public bool BookTickets(Booking booking)
        {
            var showtime = GetShowtimeById(booking.ShowtimeId);
            if (showtime != null && showtime.AvailableSeats >= booking.NumberOfSeats)
            {
                showtime.AvailableSeats -= booking.NumberOfSeats;
                booking.Id = _bookings.Count + 1;
                _bookings.Add(booking);
                return true;
            }
            return false;
        }

        private List<Movie> GetSampleMovies()
        {
            return new List<Movie>
            {
                new Movie { Id = 1, Title = "The Dark Knight", Description = "Batman fights crime in Gotham City", Genre = "Action", Duration = 152, Price = 12.99m, PosterUrl = "@/images/dark_knight.jpg" },
                new Movie { Id = 2, Title = "Inception", Description = "A mind-bending thriller", Genre = "Sci-Fi", Duration = 148, Price = 11.99m, PosterUrl = "/images/inception.jpg" },
                new Movie { Id = 3, Title = "The Godfather", Description = "A crime family saga", Genre = "Drama", Duration = 175, Price = 10.99m, PosterUrl = "/images/godfather.jpg" }
            };
        }

        private List<Showtime> GetSampleShowtimes()
        {
            return new List<Showtime>
            {
                new Showtime { Id = 1, MovieId = 1, StartTime = DateTime.Today.AddHours(14), AvailableSeats = 95 },
                new Showtime { Id = 2, MovieId = 1, StartTime = DateTime.Today.AddHours(19), AvailableSeats = 80 },
                new Showtime { Id = 3, MovieId = 2, StartTime = DateTime.Today.AddHours(16), AvailableSeats = 70 },
                new Showtime { Id = 4, MovieId = 3, StartTime = DateTime.Today.AddHours(20), AvailableSeats = 85 }
            };
        }
    }
}