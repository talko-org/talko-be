using BusinessObject.DTO;
using BusinessObject.Models;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Impl {
    public class MessageRepository : IMessageRepository {

        private readonly MessageDAO _messageDAO;
        private readonly TalkoContext _context;

        public MessageRepository(MessageDAO messageDAO , TalkoContext context) {
            _messageDAO = messageDAO;
            _context = context;
        }
        public Task<List<MessageDetailRequest>> GetMessageInChat(Guid chatId)  => _messageDAO.GetMessagesByChatIdAsync(chatId);

        public async Task<bool> EditMessageAsync(EditMessageRequest request) {
            var message = await _messageDAO.GetMessageByIdAsync(request.Id);
            if (message == null) return false;

            message.Content = request.Content;
            message.IsEdited = true;
            return await _messageDAO.UpdateMessageAsync(message);
        }

        public async Task<IEnumerable<Message>> SearchMessages(Guid chatId, string searchText) {
            return await _context.Messages
                .Include(m => m.Sender)
                .Where(m => m.ChatId == chatId && m.Content.Contains(searchText))
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();
        }

        public Task<List<Message>> GetMessagesAsync(Guid chatId) => _messageDAO.GetMessagesAsync(chatId);


        public Task SaveMessageAsync(Message message) => _messageDAO.SaveMessageAsync(message);

        public async Task<Guid> CreateChat(Guid senderId, Guid? contactId) => await _messageDAO.CreateChat(senderId, contactId);
    }
}
