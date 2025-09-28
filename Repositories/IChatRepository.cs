using BusinessObject.DTO;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories {
    public interface IChatRepository {
        Chat CreateGroupChat(string chatName, Guid creatorId, List<Guid> userIds);
        public List<ChatDTO> GetUserChats(Guid userId);
    }

}
