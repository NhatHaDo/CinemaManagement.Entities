using CinemaManagement.BLL.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaManagement.BLL.Services
{
    public interface IRoomService
    {
        Task<IEnumerable<RoomDTO>> GetAllRoomsAsync();
        Task<IEnumerable<RoomDTO>> GetActiveRoomsAsync();
        Task<RoomDTO> GetRoomByIdAsync(int id);
        Task<bool> AddRoomAsync(RoomDTO roomDto);
        Task<bool> UpdateRoomAsync(RoomDTO roomDto);
        Task<bool> DeleteRoomAsync(int id);
    }
}