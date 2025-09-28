using BusinessObject.DTO;
using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess {
    public class UserDAO {

        public UserDAO() { }

        private readonly TalkoContext _context;

        public UserDAO(TalkoContext context) {
            _context = context;
        }

        public static User GetUserByPhone(string phoneNumber) {
            var user = new User();
            try {
                using (var context = new TalkoContext()) {
                    user = context.Users.FirstOrDefault(u => u.PhoneNumber == phoneNumber);

                }
            }
            catch (Exception e) {
                throw new Exception(e.Message);
            }
            return user;
        }

        public User CreateUser(RegisterRequest request) {

            string formattedPhoneNumber = request.PhoneNumber.StartsWith("+84")
                    ? request.PhoneNumber
                    : "+84" + request.PhoneNumber.TrimStart('0');

            var user = new User() {
                Id = Guid.NewGuid(),
                DisplayName = request.DisplayName,
                Email = request.Email,
                PhoneNumber = formattedPhoneNumber
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return user;
        }

        public async Task<IEnumerable<User>> SearchUsersAsync(string query, int limit) {
            return await _context.Users
                .Where(u => u.DisplayName.Contains(query) || u.Username.Contains(query) || u.PhoneNumber.Contains(query))
                .Take(limit)
                .ToListAsync();
        }

    }
}
