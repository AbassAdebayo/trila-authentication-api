using FluentValidation;
using Microsoft.AspNetCore.Identity.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.User
{
    public class UserLoginRequestValidator : AbstractValidator<LoginRequestModel>
    {
        public UserLoginRequestValidator()
        {
            RuleFor(x => x.Email).EmailAddress().NotEmpty().WithMessage("Email is required");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required");
        }
    }

    public class ForgotPasswordValidator : AbstractValidator<ForgotPasswordRequestModel>
    {
        public ForgotPasswordValidator()
        {
            RuleFor(x => x.Email).EmailAddress().NotEmpty().WithMessage("Email is required");
        }
    }
}
