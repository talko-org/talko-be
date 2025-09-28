using BusinessObject.DTO.Contact;
using BusinessObject.Models;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories {
    public interface IContactRepository {
        public Task<GetContactRequest?> AddContactAsync(Guid userId, string phoneNumber);
        public Task<List<GetContactRequest>> GetContactsByUserIdAsync(Guid userId);
    }
}
