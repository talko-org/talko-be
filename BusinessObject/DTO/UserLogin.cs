using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO {
    public class UserLogin { 
        public Guid Id { get; set; }
        public string DisplayName { get; set; }
        public string? UserName {  get; set; }
        public string? StatusMessage { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }   
    }
}
