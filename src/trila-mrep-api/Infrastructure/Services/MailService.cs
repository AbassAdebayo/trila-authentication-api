using Domain.Configurations;
using Domain.Contracts.Messaging;
using Domain.Contracts.Services;
using Domain.TemplateEngine;
using Infrastructure.Exceptions.Messaging;
using Infrastructure.Exceptions.RazorEngine;
using Infrastructure.Messaging.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class MailService : IMailService
    {
        private readonly IMailSender _mailSender;
        private readonly IRazorEngine _razorEngibe;
        private readonly EmailConfiguration _emailConfiguration;
        private readonly ILogger<IMailSender> _logger;
        public MailService(IRazorEngine razorEngine, IMailSender mailSender, ILogger<IMailSender> logger, IOptions<EmailConfiguration> options)
        {
            _mailSender = mailSender;
            _razorEngibe = razorEngine;
            _emailConfiguration = options.Value;
            _logger = logger;
        }
        public async Task<bool> SendChangePasswordMail(string email, string name, string userPassword)
        {
            try
            {
                var model = new ChangePassword()
                {
                    Name = name,
                    Email = email,
                };
                var mailBody = await _razorEngibe.ParseAsync("ChangePasswordMail", model);
                return await _mailSender.Send(_emailConfiguration.FromEmail, _emailConfiguration.FromName, email, name, _emailConfiguration.ChangePasswordSubject, mailBody);
            }
            catch (RazorEngineException ex)
            {
                _logger.LogError(ex.Message);
                return false;
            }
            catch (MailSenderException ex)
            {
                _logger.LogError(ex.Message);
                return false;
            }

        }

        public async Task<bool> SendForgotPasswordMail(string email, string name, string passwordResetLink)
        {
            try
            {
                var model = new ForgotPassword()
                {
                    Name = name,
                    Email = email,
                    PasswordResetLink = passwordResetLink
                };
                var mailBody = await _razorEngibe.ParseAsync("ForgotPasswordMail", model);
                return await _mailSender.Send(_emailConfiguration.FromEmail, _emailConfiguration.FromName, email, name, _emailConfiguration.ForgotPasswordSubject, mailBody);
            }
            catch (RazorEngineException ex)
            {
                _logger.LogError(ex.Message);
                return false;
            }
            catch (MailSenderException ex)
            {
                _logger.LogError(ex.Message);
                return false;
            }
        }

        public async Task<bool> SendOTPCodeMail(string email, string name, string otpCode)
        {
            try
            {
                var model = new SendOTPCode()
                {
                    Name = name,
                    Email = email,
                    OTPCode = otpCode
                };
                var mailBody = await _razorEngibe.ParseAsync("SendVerificationMail", model);
                return await _mailSender.Send(_emailConfiguration.FromEmail, _emailConfiguration.FromName, email, name, _emailConfiguration.OTPCodeSubject, mailBody);
            }
            catch (RazorEngineException ex)
            {
                _logger.LogError(ex.Message);
                return false;
            }
            catch (MailSenderException ex)
            {
                _logger.LogError(ex.Message);
                return false;
            }
        }
    }
}
