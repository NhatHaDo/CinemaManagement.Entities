using CinemaManagement.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaManagement.BLL.Services
{
    public interface IReportService
    {
        Task<IEnumerable<RevenueReportDTO>> GetRevenueByDateRangeAsync(DateTime fromDate, DateTime toDate);
        Task<IEnumerable<TopMovieDTO>> GetTopMoviesAsync(int topCount, DateTime? fromDate = null, DateTime? toDate = null);
        Task<DashboardDTO> GetDashboardDataAsync();
        Task<decimal> GetRevenueTodayAsync();
        Task<decimal> GetRevenueThisMonthAsync();
        Task<int> GetTotalTicketsTodayAsync();
    }
}