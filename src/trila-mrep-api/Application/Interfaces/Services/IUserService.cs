using Application.Models;
using Application.Models.User;
using Domain.Entities;
using Microsoft.AspNetCore.Identity.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<BaseResponse<User>> RegisterUserAsync(RegisterUserRequestModel request);
        Task<BaseResponse<User>> SetUpUserAccountAsync(string email, SetUpUserAccountRequestModel request);
        public Task<BaseResponse<TokenResponseData>> CreateToken(CreateTokenRequestModel request);
        //public Task<VerifyUserResponse> VerifyUser(string token);
        public Task<VerifyUserResponse> VerifyUserAsync(string email, VerifyUserRequestModel request);
        public Task<BaseResponse> ForgotPasswordAsync(ForgotPasswordRequestModel request);
        public Task<BaseResponse> PasswordResetAsync(string token, PasswordResetRequestModel request);
    }
}
