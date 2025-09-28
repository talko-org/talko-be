using BusinessObject.Enum;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Impl {
    public class MessageStatusRepository : IMessageStatusRepository {
        private readonly MessageDAO _messageStatusDAO;

        public MessageStatusRepository(MessageDAO messageStatusDAO) {
            _messageStatusDAO = messageStatusDAO;
        }

        public async Task<bool> RevokeMessage(Guid messageId) {
            return await _messageStatusDAO.UpdateMessageStatus(messageId, MessageStatusEnum.Deleted);
        }

        public async Task<bool> EditMessage(Guid messageId) {
            return await _messageStatusDAO.UpdateMessageStatus(messageId, MessageStatusEnum.Edited);
        }

        public async Task<bool> UpdateMessageStatusForUser(Guid messageId, Guid userId, MessageStatusEnum status) {
            return await _messageStatusDAO.UpdateMessageStatusForUser(messageId, userId, status);
        }

        public async Task AddMessageStatus(Guid messageId, Guid senderId, List<Guid> receiverIds) {
            await _messageStatusDAO.AddMessageStatus(messageId, senderId, receiverIds);
        }
    }
}
