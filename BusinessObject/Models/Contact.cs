using System;
using System.Collections.Generic;

namespace BusinessObject.Models
{
    public partial class Contact
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ContactId { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual User ContactNavigation { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}
