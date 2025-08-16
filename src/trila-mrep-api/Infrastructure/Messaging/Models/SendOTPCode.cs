using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Messaging.Models
{
    public class SendOTPCode : Base
    {
        public string OTPCode { get; set; }
        public DateTime ExpiryMinutes {  get; set; }
    }
}
