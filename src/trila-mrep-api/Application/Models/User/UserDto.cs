using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.User
{
    public class UserDto
    {
        public Guid Id { get; set; }

        public string Email { get; set; }

        public IEnumerable<Role> Roles { get; set; } = new List<Role>();
    }

    public class RegisterUserRequestModel
    {
        public string Email { get; set; }

    }

    public class SetUpUserAccountRequestModel
    {
        //public Guid RoleId { get; set; }
        public string RoleName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class TokenResponseData
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string RoleName { get; set; }
        public Guid Id { get; set; }
        public string Token { get; set; }
    }

    public class CreateTokenRequestModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class VerifyUserResponse : BaseResponse
    {
        public string Email { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        //public IEnumerable<string> Roles { get; set; } = new List<string>();
        public Guid UserId { get; set; }


    }
    public class VerifyUserRequestModel
    {
        public string OTPCode { get; set; }
    }

    public class LoginResponseData
    {
        public string Email { get; set; }
        public IEnumerable<string> Roles { get; set; } = new List<string>();
        public string Token { get; set; }
        public Guid UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public class GoogleResponseData
    {
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Token { get; set; }
    }
    public class LoginResponseModel : BaseResponse
    {
        public LoginResponseData Data { get; set; }
    }

    public class LoginRequestModel
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }

    public class PasswordResetRequestModel
    {
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class ForgotPasswordRequestModel
    {
        public string Email { get; set; }
    }
}
