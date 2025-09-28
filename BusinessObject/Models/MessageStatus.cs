using System;
using System.Collections.Generic;

namespace BusinessObject.Models
{
    public partial class MessageStatus
    {
        public Guid Id { get; set; }
        public Guid? MessageId { get; set; }
        public Guid? UserId { get; set; }
        public byte? Status { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual Message? Message { get; set; }
        public virtual User? User { get; set; }
    }
}
