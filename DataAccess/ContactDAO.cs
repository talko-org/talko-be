using BusinessObject.DTO.Contact;
using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess {
    public class ContactDAO {
        private readonly TalkoContext _context;

        public ContactDAO(TalkoContext context) {
            _context = context;
        }

        public async Task<User?> GetUserByPhoneNumberAsync(string phoneNumber) {
            return await _context.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
        }

        public async Task<bool> ContactExistsAsync(Guid userId, Guid contactId) {
            return await _context.Contacts
                .AnyAsync(c => c.UserId == userId && c.ContactId == contactId);
        }

        public async Task AddContactAsync(Contact contact) {
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();
        }

        public async Task<List<GetContactRequest>> GetContactsByUserIdAsync(Guid userId) {
            return await _context.Contacts.Include(c => c.User)
                .Where(c => c.UserId == userId)
                .Select(c => new GetContactRequest {
                    ContactId = c.ContactId,
                    AvatarUrl = c.ContactNavigation.AvatarUrl,
                    DisplayName = c.ContactNavigation.DisplayName,
                    PhoneNumber = c.ContactNavigation.PhoneNumber,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();
        }

    }
}
