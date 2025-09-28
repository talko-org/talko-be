using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO {
    public class ChatDTO {
        public Guid ChatId { get; set; }
        public string ChatName { get; set; }
        public string ChatAvatar { get; set; }
        public MessageDTO LastMessage { get; set; }
    }
}
