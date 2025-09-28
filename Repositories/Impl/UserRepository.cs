using BusinessObject.DTO;
using BusinessObject.DTO.User;
using BusinessObject.Models;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Impl
{
    public class UserRepository : IUserRepository
    {
        private readonly UserDAO _userDAO;
        private readonly TalkoContext _context;


        public UserRepository(UserDAO userDAO, TalkoContext context) {
            _userDAO = userDAO;
            _context = context;
        }

        public User CreateUser(RegisterRequest request) => _userDAO.CreateUser(request);

        public User GetUserByPhone(string phoneNumber) => UserDAO.GetUserByPhone(phoneNumber);

        public async Task<IEnumerable<SearchUserRequest>> GetAll() {
            var users = await _context.Users.ToListAsync();
            return users.Select(u => new SearchUserRequest {
                Id = u.Id,
                DisplayName = u.DisplayName,
                UserName = u.Username,
                PhoneNumber = u.PhoneNumber,
                AvatarUrl = u.AvatarUrl,
                CreatedAt = u.CreatedAt,
                Email = u.Email
            });
        }

        public async Task<IEnumerable<User>> GetAllExport() {
            var users = await _context.Users.ToListAsync();
            return users;
        }


        public async Task<IEnumerable<SearchUserRequest>> SearchUsersAsync(string query, int limit) {
            var users = await _userDAO.SearchUsersAsync(query, limit);
            return users.Select(u => new SearchUserRequest {
                Id = u.Id,
                DisplayName = u.DisplayName,
                UserName = u.Username,
                PhoneNumber = u.PhoneNumber
            });
        }

        public async Task<User> GetUserById(Guid userId) {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<bool> UpdateUserProfile(Guid userId, UpdateUserProfileRequest request) {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) {
                return false;
            }

            user.DisplayName = request.DisplayName ?? user.DisplayName;
            user.StatusMessage = request.StatusMessage ?? user.StatusMessage;
            user.Username = request.Username ?? user.Username;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<User> GetUserByUsername(string username) {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<bool> UpdateUserAvatar(Guid userId, string avatarUrl) {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) {
                return false;
            }

            user.AvatarUrl = avatarUrl;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
