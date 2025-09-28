using System;
using System.Collections.Generic;

namespace BusinessObject.Models
{
    public partial class User
    {
        public User()
        {
            ChatMembers = new HashSet<ChatMember>();
            ContactContactNavigations = new HashSet<Contact>();
            ContactUsers = new HashSet<Contact>();
            MessageStatuses = new HashSet<MessageStatus>();
            Messages = new HashSet<Message>();
            Notifications = new HashSet<Notification>();
        }

        public Guid Id { get; set; }
        public string? DisplayName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? AvatarUrl { get; set; }
        public string? StatusMessage { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? Username { get; set; }
        public bool IsDeleted { get; set; }
        public string Email { get; set; } = null!;
        public bool? Active { get; set; }

        public virtual ICollection<ChatMember> ChatMembers { get; set; }
        public virtual ICollection<Contact> ContactContactNavigations { get; set; }
        public virtual ICollection<Contact> ContactUsers { get; set; }
        public virtual ICollection<MessageStatus> MessageStatuses { get; set; }
        public virtual ICollection<Message> Messages { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; }
    }
}
