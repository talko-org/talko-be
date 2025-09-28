using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Contact {
    public class AddContactRequest {
        public Guid UserId { get; set; }
        public string PhoneNumber { get; set; }
    }
}
