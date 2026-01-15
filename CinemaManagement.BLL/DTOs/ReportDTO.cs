using System;

namespace CinemaManagement.BLL.DTOs
{
    public class RevenueReportDTO
    {
        public DateTime Date { get; set; }
        public int TotalTickets { get; set; }
        public decimal TotalRevenue { get; set; }

        public string DateDisplay => Date.ToString("dd/MM/yyyy");
        public string RevenueDisplay => $"{TotalRevenue:N0} VNĐ";
    }

    public class TopMovieDTO
    {
        public string MovieName { get; set; }
        public int TotalTickets { get; set; }
        public decimal TotalRevenue { get; set; }

        public string RevenueDisplay => $"{TotalRevenue:N0} VNĐ";
    }

    public class DashboardDTO
    {
        public int TotalMovies { get; set; }
        public int TotalShowtimes { get; set; }
        public int TotalTicketsToday { get; set; }
        public decimal RevenueToday { get; set; }
        public int TotalTicketsThisMonth { get; set; }
        public decimal RevenueThisMonth { get; set; }

        public string RevenueTodayDisplay => $"{RevenueToday:N0} VNĐ";
        public string RevenueThisMonthDisplay => $"{RevenueThisMonth:N0} VNĐ";
    }
}