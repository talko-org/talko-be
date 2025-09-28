using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO {
    public class MessageDetailRequest {
        public Guid MessageId { get; set; }
        public Guid SenderId { get; set; }
        public string SenderName { get; set; }
        public string? SenderAvatar { get; set; }
        public string Content { get; set; }
        public string MessageType { get; set; }
        public string? FileUrl { get; set; }
        public DateTime SentAt { get; set; }
        public bool? IsEdited { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
