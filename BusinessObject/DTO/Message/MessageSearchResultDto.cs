using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Message {
    public class MessageSearchResultDto {
        public Guid MessageId { get; set; }
        public Guid ChatId { get; set; }
        public string Content { get; set; }
        public Guid SenderId { get; set; }
        public string SenderName { get; set; }
        public string SenderAvatar { get; set; }
        public DateTime SentAt { get; set; }
        public bool? IsEdited { get; set; }
    }
}
