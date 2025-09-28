using BusinessObject.DTO;
using BusinessObject.Models;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Impl {
    public class ChatRepository : IChatRepository {
        public Chat CreateGroupChat(string chatName, Guid creatorId, List<Guid> userIds) => ChatDAO.CreateGroupChat(chatName, creatorId, userIds);

        public List<ChatDTO> GetUserChats(Guid userId) => ChatDAO.GetUserChatsAsync(userId);
    }
}
