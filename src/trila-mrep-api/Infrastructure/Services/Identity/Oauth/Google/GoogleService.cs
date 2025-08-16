using Application.Models;
using Application.Models.User;
using Domain.Contracts.Repositories;
using Domain.Contracts.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Identity.Oauth.Google
{
    public class GoogleService : IGoogleService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<Domain.Entities.User> _userManager;
        private readonly IIdentityService _identityService;
        private readonly ILogger<GoogleService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public GoogleService(IUserRepository userRepository, UserManager<User> userManager, IIdentityService identityService,
            ILogger<GoogleService> logger, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _userManager = userManager;
            _identityService = identityService;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<BaseResponse<GoogleResponseData>> GoogleResponse()
        {
            var result = await _httpContextAccessor.HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            var user = result?.Principal;
            if (user == null || !user.Identity.IsAuthenticated)
            {
                return new BaseResponse<GoogleResponseData>
                {
                    IsSuccess = false,
                    Message = "User not authenticated"
                };
            }
            var email = user.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var name = user.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;

            // Check if the user already exists in the database
            var existingUser = _userRepository.GetByEmailAsync(email).Result;
            if (existingUser != null)
            {
                return new BaseResponse<GoogleResponseData>
                {
                    IsSuccess = true,
                    Message = "User already exists",
                    Data = new GoogleResponseData
                    {
                        Email = existingUser.Email,
                        FullName = existingUser.FirstName,
                        Token = _identityService.GenerateToken(existingUser, Array.Empty<string>()),

                    }
                };

            }
            var newUser = new User
            {
                Email = email,
                FirstName = name,
                OAuthProvider = Domain.Enums.OAuthProvider.Google,
                OAuthId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow,
            };

            var createUser = await _userManager.CreateAsync(newUser);
            if (createUser.Succeeded)
            {
                await _unitOfWork.SaveChangesAsync();
                return new BaseResponse<GoogleResponseData>
                {
                    IsSuccess = true,
                    Message = "User created successfully",
                    Data = new GoogleResponseData
                    {
                        Email = newUser.Email,
                        FullName = newUser.FirstName,
                        Token = _identityService.GenerateToken(newUser, Array.Empty<string>()),
                    }
                };
            }
            else
            {
                return new BaseResponse<GoogleResponseData>
                {
                    IsSuccess = false,
                    Message = "Error creating user",
                };
            }

        }
    }
}
