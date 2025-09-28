using BusinessObject.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories {
    public interface IMessageStatusRepository {
        Task<bool> RevokeMessage(Guid messageId);
        Task<bool> EditMessage(Guid messageId);
        Task<bool> UpdateMessageStatusForUser(Guid messageId, Guid userId, MessageStatusEnum status);
        Task AddMessageStatus(Guid messageId, Guid senderId, List<Guid> receiverIds);
    }
}
