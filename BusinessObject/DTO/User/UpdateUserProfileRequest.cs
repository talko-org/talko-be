using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.User {
    public class UpdateUserProfileRequest {
        public string DisplayName { get; set; }
        public string StatusMessage { get; set; }
        public string Username { get; set; }
    }
}
