using BusinessObject.DTO;
using BusinessObject.DTO.User;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories {
    public interface IUserRepository {
        User GetUserByPhone(string phoneNumber);
        Task<IEnumerable<SearchUserRequest>> SearchUsersAsync(string query, int limit);
        User CreateUser(RegisterRequest request);
        public Task<User> GetUserById(Guid userId);
        public Task<bool> UpdateUserProfile(Guid userId, UpdateUserProfileRequest request);
        public Task<bool> UpdateUserAvatar(Guid userId, string avatarUrl);
        public Task<User> GetUserByUsername(string username);
        public Task<IEnumerable<SearchUserRequest>> GetAll();
        public Task<IEnumerable<User>> GetAllExport();
    }
}
