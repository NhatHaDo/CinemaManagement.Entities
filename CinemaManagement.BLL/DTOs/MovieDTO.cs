using System;

namespace CinemaManagement.BLL.DTOs
{
    public class MovieDTO
    {
        public int MovieID { get; set; }
        public string MovieName { get; set; }
        public string Genre { get; set; }
        public string Director { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; }
        public string PosterPath { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public bool IsActive { get; set; }
        public string? Email { get; set; }
        public int TotalShowtimes { get; set; }
        public string DurationDisplay => $"{Duration} phút";
    }
}