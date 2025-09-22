namespace MovieTheaterBooking.Models
{
    public class Showtime
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public DateTime StartTime { get; set; }
        public int AvailableSeats { get; set; }
        public int TotalSeats { get; set; } = 100;
        public Movie? Movie { get; set; }
    }
}