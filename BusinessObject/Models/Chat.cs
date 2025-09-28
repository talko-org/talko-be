using System;
using System.Collections.Generic;

namespace BusinessObject.Models
{
    public partial class Chat
    {
        public Chat()
        {
            ChatMembers = new HashSet<ChatMember>();
            Messages = new HashSet<Message>();
        }

        public Guid Id { get; set; }
        public string? ChatName { get; set; }
        public bool IsGroup { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<ChatMember> ChatMembers { get; set; }
        public virtual ICollection<Message> Messages { get; set; }
    }
}
