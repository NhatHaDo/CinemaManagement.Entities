using CinemaManagement.BLL.DTOs;
using CinemaManagement.DAL.UnitOfWork;
using CinemaManagement.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaManagement.BLL.Services
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoomService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<RoomDTO>> GetAllRoomsAsync()
        {
            var rooms = await _unitOfWork.Rooms.GetAllAsync();
            return rooms.Select(r => MapToDTO(r));
        }

        public async Task<IEnumerable<RoomDTO>> GetActiveRoomsAsync()
        {
            var rooms = await _unitOfWork.Rooms.GetAllAsync();
            return rooms.Where(r => r.IsActive).Select(r => MapToDTO(r));
        }

        public async Task<RoomDTO> GetRoomByIdAsync(int id)
        {
            var room = await _unitOfWork.Rooms.GetByIdAsync(id);
            return room != null ? MapToDTO(room) : null;
        }

        public async Task<bool> AddRoomAsync(RoomDTO roomDto)
        {
            try
            {
                var room = MapToEntity(roomDto);
                await _unitOfWork.Rooms.AddAsync(room);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding room: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateRoomAsync(RoomDTO roomDto)
        {
            try
            {
                var room = await _unitOfWork.Rooms.GetByIdAsync(roomDto.RoomID);
                if (room == null)
                    return false;

                room.RoomName = roomDto.RoomName;
                room.Capacity = roomDto.Capacity;
                room.IsActive = roomDto.IsActive;

                _unitOfWork.Rooms.Update(room);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating room: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            try
            {
                var room = await _unitOfWork.Rooms.GetByIdAsync(id);
                if (room == null)
                    return false;

                room.IsActive = false;
                _unitOfWork.Rooms.Update(room);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting room: {ex.Message}");
                return false;
            }
        }

        private RoomDTO MapToDTO(Room room)
        {
            return new RoomDTO
            {
                RoomID = room.RoomID,
                RoomName = room.RoomName,
                Capacity = room.Capacity,
                IsActive = room.IsActive
            };
        }

        private Room MapToEntity(RoomDTO dto)
        {
            return new Room
            {
                RoomID = dto.RoomID,
                RoomName = dto.RoomName,
                Capacity = dto.Capacity,
                IsActive = dto.IsActive
            };
        }
    }
}