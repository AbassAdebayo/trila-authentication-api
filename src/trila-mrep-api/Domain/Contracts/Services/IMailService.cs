using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts.Services
{
    public interface IMailService
    {
        public Task<bool> SendForgotPasswordMail(string email, string name, string passwordResetLink);

        public Task<bool> SendChangePasswordMail(string email, string name, string userPassword);

        public Task<bool> SendOTPCodeMail(string email, string name, string otpCode);
    }
}
