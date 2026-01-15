using CinemaManagement.BLL.DTOs;
using CinemaManagement.DAL.UnitOfWork;
using CinemaManagement.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaManagement.BLL.Services
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // DASHBOARD

        public async Task<DashboardDTO> GetDashboardDataAsync()
        {
            try
            {
                var today = DateTime.Today;
                var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);

                var allMovies = await _unitOfWork.Movies.GetAllAsync();
                var activeMovies = allMovies?.Where(m => m.IsActive) ?? Enumerable.Empty<Movie>();

                var allShowtimes = await _unitOfWork.Showtimes.GetAllAsync();
                var todayShowtimes = allShowtimes?.Where(s => s.ShowDate.Date == today) ?? Enumerable.Empty<Showtime>();

                // Load Tickets với TicketDetails
                var allTickets = await _unitOfWork.Tickets.GetAllAsync();

                // HÔM NAY - ĐẾM GHẾ
                var todayTickets = allTickets?.Where(t =>
                    t.BookingDate.Date == today &&
                    t.Status == "Confirmed") ?? Enumerable.Empty<Ticket>();

                var todaySeatsCount = todayTickets.Sum(t => t.TicketDetails?.Count ?? 0);
                var todayRevenue = todayTickets.Sum(t => t.TotalAmount);

                // THÁNG NÀY - ĐẾM GHẾ
                var monthTickets = allTickets?.Where(t =>
                    t.BookingDate >= firstDayOfMonth &&
                    t.BookingDate < firstDayOfMonth.AddMonths(1) &&
                    t.Status == "Confirmed") ?? Enumerable.Empty<Ticket>();

                var monthSeatsCount = monthTickets.Sum(t => t.TicketDetails?.Count ?? 0);
                var monthRevenue = monthTickets.Sum(t => t.TotalAmount);

                return new DashboardDTO
                {
                    TotalMovies = activeMovies.Count(),
                    TotalShowtimes = todayShowtimes.Count(),
                    TotalTicketsToday = todaySeatsCount,
                    RevenueToday = todayRevenue,
                    TotalTicketsThisMonth = monthSeatsCount,
                    RevenueThisMonth = monthRevenue
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in GetDashboardDataAsync: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
                return new DashboardDTO();
            }
        }

        // REVENUE BY DATE RANGE
        public async Task<IEnumerable<RevenueReportDTO>> GetRevenueByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var allTickets = await _unitOfWork.Tickets.GetAllAsync();

                var tickets = allTickets?.Where(t =>
                    t.BookingDate.Date >= fromDate.Date &&
                    t.BookingDate.Date <= toDate.Date &&
                    t.Status == "Confirmed") ?? Enumerable.Empty<Ticket>();

                // ĐẾM GHẾ theo ngày
                var report = tickets
                    .GroupBy(t => t.BookingDate.Date)
                    .Select(g => new RevenueReportDTO
                    {
                        Date = g.Key,
                        TotalTickets = g.Sum(t => t.TicketDetails?.Count ?? 0),
                        TotalRevenue = g.Sum(t => t.TotalAmount)
                    })
                    .OrderBy(r => r.Date);

                // Thêm ngày trống
                var allDates = new List<RevenueReportDTO>();
                for (var date = fromDate.Date; date <= toDate.Date; date = date.AddDays(1))
                {
                    var existingData = report.FirstOrDefault(r => r.Date == date);
                    if (existingData != null)
                    {
                        allDates.Add(existingData);
                    }
                    else
                    {
                        allDates.Add(new RevenueReportDTO
                        {
                            Date = date,
                            TotalTickets = 0,
                            TotalRevenue = 0
                        });
                    }
                }

                return allDates;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in GetRevenueByDateRangeAsync: {ex.Message}");
                return new List<RevenueReportDTO>();
            }
        }

        // TOP MOVIES
        public async Task<IEnumerable<TopMovieDTO>> GetTopMoviesAsync(int topCount, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var allMovies = await _unitOfWork.Movies.GetAllAsync();
                var allShowtimes = await _unitOfWork.Showtimes.GetAllAsync();
                var allTickets = await _unitOfWork.Tickets.GetAllAsync();

                // Filter tickets
                var filteredTickets = allTickets?.Where(t => t.Status == "Confirmed") ?? Enumerable.Empty<Ticket>();

                if (fromDate.HasValue)
                {
                    filteredTickets = filteredTickets.Where(t => t.BookingDate.Date >= fromDate.Value.Date);
                }

                if (toDate.HasValue)
                {
                    filteredTickets = filteredTickets.Where(t => t.BookingDate.Date <= toDate.Value.Date);
                }

                // ĐẾM GHẾ
                var movieStats = from movie in allMovies ?? Enumerable.Empty<Movie>()
                                 join showtime in allShowtimes ?? Enumerable.Empty<Showtime>()
                                     on movie.MovieID equals showtime.MovieID
                                 join ticket in filteredTickets
                                     on showtime.ShowtimeID equals ticket.ShowtimeID into ticketGroup
                                 from ticket in ticketGroup.DefaultIfEmpty()
                                 group ticket by new { movie.MovieID, movie.MovieName } into g
                                 select new TopMovieDTO
                                 {
                                     MovieName = g.Key.MovieName,
                                     TotalTickets = g.Sum(t => t?.TicketDetails?.Count ?? 0),
                                     TotalRevenue = g.Sum(t => t?.TotalAmount ?? 0)
                                 };

                var topMovies = movieStats
                    .OrderByDescending(m => m.TotalRevenue)
                    .Take(topCount)
                    .ToList();

                return topMovies;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in GetTopMoviesAsync: {ex.Message}");
                return new List<TopMovieDTO>();
            }
        }

        // REVENUE TODAY
        public async Task<decimal> GetRevenueTodayAsync()
        {
            try
            {
                var today = DateTime.Today;
                var allTickets = await _unitOfWork.Tickets.GetAllAsync();
                var todayTickets = allTickets?.Where(t =>
                    t.BookingDate.Date == today &&
                    t.Status == "Confirmed") ?? Enumerable.Empty<Ticket>();
                return todayTickets.Sum(t => t.TotalAmount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in GetRevenueTodayAsync: {ex.Message}");
                return 0;
            }
        }

        // REVENUE THIS MONTH
        public async Task<decimal> GetRevenueThisMonthAsync()
        {
            try
            {
                var today = DateTime.Today;
                var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
                var allTickets = await _unitOfWork.Tickets.GetAllAsync();
                var monthTickets = allTickets?.Where(t =>
                    t.BookingDate >= firstDayOfMonth &&
                    t.BookingDate < firstDayOfMonth.AddMonths(1) &&
                    t.Status == "Confirmed") ?? Enumerable.Empty<Ticket>();
                return monthTickets.Sum(t => t.TotalAmount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in GetRevenueThisMonthAsync: {ex.Message}");
                return 0;
            }
        }

        // TOTAL TICKETS TODAY
        public async Task<int> GetTotalTicketsTodayAsync()
        {
            try
            {
                var today = DateTime.Today;
                var allTickets = await _unitOfWork.Tickets.GetAllAsync();
                var todayTickets = allTickets?.Where(t =>
                    t.BookingDate.Date == today &&
                    t.Status == "Confirmed") ?? Enumerable.Empty<Ticket>();

                return todayTickets.Sum(t => t.TicketDetails?.Count ?? 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in GetTotalTicketsTodayAsync: {ex.Message}");
                return 0;
            }
        }
    }
}