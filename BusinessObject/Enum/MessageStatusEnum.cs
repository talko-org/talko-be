using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Enum {
    public enum MessageStatusEnum : byte {
        Sent = 0,    
        Unseen = 1,  
        Seen = 2,    
        Deleted = 3,  
        Edited = 4    
    }

}
