using System;
using System.Collections.Generic;

namespace BusinessObject.Models
{
    public partial class ChatMember
    {
        public Guid Id { get; set; }
        public Guid ChatId { get; set; }
        public Guid? UserId { get; set; }
        public string? Role { get; set; }
        public DateTime? JoinedAt { get; set; }
        public virtual Chat? Chat { get; set; }
        public virtual User? User { get; set; }
    }
}
