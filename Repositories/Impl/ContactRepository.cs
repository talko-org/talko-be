using BusinessObject.DTO.Contact;
using BusinessObject.Models;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Impl {
    public class ContactRepository : IContactRepository {
        private readonly ContactDAO _contactDAO;
        private readonly MessageDAO _messageDAO;

        public ContactRepository(ContactDAO contactDAO, MessageDAO messageDAO) {
            _contactDAO = contactDAO;
            _messageDAO = messageDAO;
        }

        public async Task<List<GetContactRequest>> GetContactsByUserIdAsync(Guid userId) {
            return await _contactDAO.GetContactsByUserIdAsync(userId);
        }


        public async Task<GetContactRequest?> AddContactAsync(Guid userId, string phoneNumber) {
            var contactUser = await _contactDAO.GetUserByPhoneNumberAsync(phoneNumber);
            if (contactUser == null) {
                return null; 
            }

            bool contactExists = await _contactDAO.ContactExistsAsync(userId, contactUser.Id);
            if (contactExists) {
                return null; 
            }

            var contact = new Contact {
                Id = Guid.NewGuid(),
                UserId = userId,
                ContactId = contactUser.Id,
                CreatedAt = DateTime.Now
            };

            await _contactDAO.AddContactAsync(contact);

            await _messageDAO.CreateChat(userId, contact.ContactId);

            return new GetContactRequest {
                ContactId = contact.ContactId,
                CreatedAt = contact.CreatedAt,
                DisplayName = contactUser.DisplayName,
                PhoneNumber = contactUser.PhoneNumber
            };
        }


    }

}
