using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO {
    public class VerifyOtpRequest {
        public string PhoneNumber { get; set; }
        public string Otp { get; set; }
    }
}

