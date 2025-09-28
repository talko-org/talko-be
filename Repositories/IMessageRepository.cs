using BusinessObject.DTO;
using BusinessObject.Models;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories {
    public interface IMessageRepository {
        public Task<List<MessageDetailRequest>> GetMessageInChat(Guid chatId);
        Task SaveMessageAsync(Message message);
        Task<List<Message>> GetMessagesAsync(Guid chatId);
        Task<bool> EditMessageAsync(EditMessageRequest request);

        public Task<Guid> CreateChat(Guid senderId, Guid? contactId);
        public Task<IEnumerable<Message>> SearchMessages(Guid chatId, string searchText);

    }
}
