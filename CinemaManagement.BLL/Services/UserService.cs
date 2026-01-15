using CinemaManagement.BLL.DTOs;
using CinemaManagement.BLL.Helpers;
using CinemaManagement.DAL.UnitOfWork;
using CinemaManagement.Entities.Models;
using System;
using System.Threading.Tasks;

namespace CinemaManagement.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<LoginResultDTO> LoginAsync(LoginDTO loginDto)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(loginDto.Username))
                    return new LoginResultDTO
                    {
                        Success = false,
                        Message = "Vui lòng nhập tên đăng nhập"
                    };

                if (string.IsNullOrWhiteSpace(loginDto.Password))
                    return new LoginResultDTO
                    {
                        Success = false,
                        Message = "Vui lòng nhập mật khẩu"
                    };

                // Tìm user
                var user = await _unitOfWork.Users.GetByUsernameAsync(loginDto.Username);
                if (user == null)
                    return new LoginResultDTO
                    {
                        Success = false,
                        Message = "Tên đăng nhập không tồn tại"
                    };

                // Kiểm tra active
                if (!user.IsActive)
                    return new LoginResultDTO
                    {
                        Success = false,
                        Message = "Tài khoản đã bị khóa"
                    };

                // Verify password
                bool isValidPassword = PasswordHelper.VerifyPassword(loginDto.Password, user.PasswordHash);
                if (!isValidPassword)
                    return new LoginResultDTO
                    {
                        Success = false,
                        Message = "Mật khẩu không chính xác"
                    };

                // Success
                return new LoginResultDTO
                {
                    Success = true,
                    Message = "Đăng nhập thành công",
                    User = new UserDTO
                    {
                        UserID = user.UserID,
                        Username = user.Username,
                        FullName = user.FullName,
                        Email = user.Email,
                        RoleID = user.RoleID,
                        RoleName = user.Role?.RoleName,
                        IsActive = user.IsActive
                    }
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during login: {ex.Message}");
                return new LoginResultDTO
                {
                    Success = false,
                    Message = "Lỗi hệ thống. Vui lòng thử lại"
                };
            }
        }

        public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                if (user == null)
                    return false;

                // Verify old password
                if (!PasswordHelper.VerifyPassword(oldPassword, user.PasswordHash))
                    throw new Exception("Mật khẩu cũ không chính xác");

                // Validation new password
                if (newPassword.Length < 6)
                    throw new Exception("Mật khẩu mới phải có ít nhất 6 ký tự");

                // Hash new password
                user.PasswordHash = PasswordHelper.HashPassword(newPassword);
                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error changing password: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> CreateUserAsync(UserDTO userDto, string password)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(userDto.Username))
                    throw new ArgumentException("Tên đăng nhập không được để trống");

                if (password.Length < 6)
                    throw new ArgumentException("Mật khẩu phải có ít nhất 6 ký tự");

                // Kiểm tra username trùng
                var exists = await _unitOfWork.Users.IsUsernameExistsAsync(userDto.Username);
                if (exists)
                    throw new Exception("Tên đăng nhập đã tồn tại");

                // Create user
                var user = new User
                {
                    Username = userDto.Username,
                    PasswordHash = PasswordHelper.HashPassword(password),
                    FullName = userDto.FullName,
                    Email = userDto.Email,
                    RoleID = userDto.RoleID,
                    IsActive = true
                };

                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating user: {ex.Message}");
                throw;
            }
        }

        public async Task<UserDTO> GetUserByIdAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetUserWithRoleAsync(userId);
            if (user == null)
                return null;

            return new UserDTO
            {
                UserID = user.UserID,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                RoleID = user.RoleID,
                RoleName = user.Role?.RoleName,
                IsActive = user.IsActive
            };
        }
    }
}