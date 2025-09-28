using System;
using System.Collections.Generic;

namespace BusinessObject.Models
{
    public partial class Message
    {
        public Message()
        {
            MessageStatuses = new HashSet<MessageStatus>();
        }

        public Guid Id { get; set; }
        public Guid? ChatId { get; set; }
        public Guid SenderId { get; set; }
        public string? Content { get; set; }
        public string? MessageType { get; set; }
        public string? FileUrl { get; set; }
        public DateTime SentAt { get; set; }
        public bool? IsEdited { get; set; }
        public bool IsDeleted { get; set; }

        public virtual Chat? Chat { get; set; }
        public virtual User? Sender { get; set; }
        public virtual ICollection<MessageStatus> MessageStatuses { get; set; }
    }
}
