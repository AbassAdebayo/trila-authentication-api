using Application.Models.User;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Implementation.User
{
    public class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequestModel>
    {
        public RegisterUserRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Email is required");
        }
    }

    public class SetUpUserAccountValidator : AbstractValidator<SetUpUserAccountRequestModel>
    {
        public SetUpUserAccountValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("First name is required");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Last name is required");
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Phone number is required");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required");
            RuleFor(x => x.ConfirmPassword).NotEmpty().WithMessage("Confirm password is required");
            RuleFor(x => x.ConfirmPassword).Equal(x => x.Password).WithMessage("Passwords do not match");
        }
    }

    public class VerifyUserValidator : AbstractValidator<VerifyUserRequestModel>
    {
        public VerifyUserValidator()
        {
            RuleFor(x => x.OTPCode).NotEmpty().WithMessage("OTP code is required");

        }
    }

    public class CreateTokenValidator : AbstractValidator<CreateTokenRequestModel>
    {
        public CreateTokenValidator()
        {
            RuleFor(x => x.Email).EmailAddress().NotEmpty().WithMessage("Email is required");
        }
    }
}
