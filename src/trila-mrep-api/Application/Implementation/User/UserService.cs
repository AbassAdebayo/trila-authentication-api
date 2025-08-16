using Application.Interfaces.Services;
using Application.Models;
using Application.Models.User;
using Domain.Contracts.Repositories;
using Domain.Contracts.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Implementation.User
{
    public class UserService : IUserService
    {
        private readonly IIdentityService _identityService;
        private readonly UserManager<Domain.Entities.User> _userManager;
        private readonly IUserRepository _userRepository;
        private readonly IMailService _mailService;
        private readonly ILogger<UserService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public UserService(IUserRepository userRepository, IIdentityService identityService, 
            IMailService mailService, IUnitOfWork unitOfWork, ILogger<UserService> logger, 
            UserManager<Domain.Entities.User> userManager, IConfiguration configuration)
        {
            _identityService = identityService;
            _userManager = userManager;
            _userRepository = userRepository;
            _mailService = mailService;
            _configuration = configuration;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }
        public async Task<BaseResponse<Domain.Entities.User>> RegisterUserAsync(RegisterUserRequestModel request)
        {
            // Check if user already exists
           var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user !=null && user.IsEmailConfirmed)
            {
                _logger.LogWarning("User already exists");
                return new BaseResponse<Domain.Entities.User>
                {
                    Message = "User already exists",
                    IsSuccess = false
                };
            }

            // Register user
            var newUser = new Domain.Entities.User(Guid.NewGuid(), request.Email);
            newUser.OAuthProvider = Domain.Enums.OAuthProvider.Email;
            newUser.OTPCode = GenerateOTP();
            newUser.OTPExpiry = DateTime.UtcNow.AddMinutes(5);
            var createUser = await _userManager.CreateAsync(newUser);

            //Send OTP
            var sent = await _mailService.SendOTPCodeMail(request.Email, request.Email, $"Your OTP is {newUser.OTPCode}");
            if(!sent)
            {
                _logger.LogError("OTP not sent");
                return new BaseResponse<Domain.Entities.User>
                {
                    Message = "OTP not sent",
                    IsSuccess = false
                };
            }
            // Save to db
            await _unitOfWork.SaveChangesAsync();

            if(createUser == null)
            {
                _logger.LogError("User registration failed");
                return new BaseResponse<Domain.Entities.User>
                {
                    Message = "User registration failed",
                    IsSuccess = false
                };
            }

            
            _logger.LogInformation($"An OTP code has been sent to {request.Email} for verification");
            return new BaseResponse<Domain.Entities.User>
            {
                //Data = createUser,
                Message = $"An OTP code has been sent to {request.Email} for verification",
                IsSuccess = true
            };
        }

        public async Task<BaseResponse<Domain.Entities.User>> SetUpUserAccountAsync(string email, SetUpUserAccountRequestModel request)
        {
            // Get user
            var getUser = await _userManager.FindByEmailAsync(email);
            if (getUser == null)
            {
                _logger.LogWarning("User not found");
                return new BaseResponse<Domain.Entities.User>
                {
                    Message = "User not found",
                    IsSuccess = false
                };
            }

            // Check if email is confirmed
            if(!getUser.IsEmailConfirmed)
            {
                _logger.LogWarning("Email not confirmed");
                return new BaseResponse<Domain.Entities.User>
                {
                    Message = "Email not confirmed",
                    IsSuccess = false
                };
            }

            // Check password match
            if (request.Password != request.ConfirmPassword)
            {
                _logger.LogWarning("Passwords do not match");
                return new BaseResponse<Domain.Entities.User>
                {
                    Message = "Passwords do not match",
                    IsSuccess = false
                };
            }

            // Validate password
            var (isValidPassword, passwordError) = ValidatePassword(request.Password);
            if(!isValidPassword)
            {
                _logger.LogWarning(passwordError);
                return new BaseResponse<Domain.Entities.User>
                {
                    Message = passwordError,
                    IsSuccess = false
                };
            }

            // Set password and password hash
            var hashSalt = Guid.NewGuid().ToString();
            var passwordHash = _identityService.GetPasswordHash(request.Password, hashSalt);

            // Set up user account
            getUser.FirstName = request.FirstName;
            getUser.LastName = request.LastName;
            getUser.PhoneNumber = request.PhoneNumber;
            getUser.ChangePassword(passwordHash, hashSalt);
            getUser.UpdatedAt = DateTime.UtcNow;

            // Get role

            var result = await _userManager.AddToRoleAsync(getUser, request.RoleName);

            if(!result.Succeeded)
            {
                return new BaseResponse<Domain.Entities.User>
                {
                    Message = $"Unable to add user to role",
                    IsSuccess = false
                };
            }
            var userRoles = await _userManager.GetRolesAsync(getUser);

            _identityService.GenerateToken(getUser, userRoles);

            //Update user
            var updateUser = await _userManager.UpdateAsync(getUser);
            if (updateUser == null)
            {
                _logger.LogError("User account setup failed");
                return new BaseResponse<Domain.Entities.User>
                {
                    Message = "User account setup failed",
                    IsSuccess = false
                };
            }

            return new BaseResponse<Domain.Entities.User>
            {
                //Data = updateUser,
                Message = "User account setup successfully",
                IsSuccess = true
            };

        }

        public async Task<BaseResponse<TokenResponseData>> CreateToken(CreateTokenRequestModel request)
        {
            //Check if user exists
            var user = await _userRepository.GetByEmailAsync(request.Email);
             if(user == null)
             {
                _logger.LogWarning("Incorrect email or password");
                return new BaseResponse<TokenResponseData>
                {
                    Message = "Incorrect email or password",
                    IsSuccess = false
                };
             }
            if (!user.IsEmailConfirmed)
            {
                _logger.LogWarning("User not verified");
                return new BaseResponse<TokenResponseData>
                {
                    Message = "User not verified",
                    IsSuccess = false
                };
            }

            //Check password
            var check = await _userManager.CheckPasswordAsync(user, $"{request.Password}{user.HashSalt}");
            if (!check)
            {
                _logger.LogWarning("Incorrect email or password");
                return new BaseResponse<TokenResponseData>
                {
                    Message = "Incorrect email or password",
                    IsSuccess = false
                };
            }

            // generate token 
            var roles = user.Roles.Select(r => r.Role.Name).ToArray();
            var token = _identityService.GenerateToken(user, roles);

            var data = new TokenResponseData
            {
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Token = token,
                RoleName = string.Join(",", roles),
            };

            return new BaseResponse<TokenResponseData>
            {
                Data = data,
                IsSuccess = true,
                Message = "Token generated"
            };

        }

        public async Task<VerifyUserResponse> VerifyUserAsync(string email, VerifyUserRequestModel request)
        {
            //Check if user exists
            var user = await _userRepository.GetByEmailAsync(email);
            if(user == null)
            {
                _logger.LogWarning("Unable to find user");
                return new VerifyUserResponse
                {
                    Message = "Unable to find user",
                    Status = false,
                };
            }

            if(user.OTPCode != request.OTPCode)
            {
                _logger.LogWarning("Invalid or expired OTP code");
                return new VerifyUserResponse
                {
                    Message = "Invalid or expired OTP code",
                    Status = false,
                };
            }
            if(user.OTPExpiry < DateTime.UtcNow)
            {
                _logger.LogWarning("Invalid or expired OTP code");
                return new VerifyUserResponse
                {
                    Message = "Invalid or expired OTP code",
                    Status = false,
                };
            }

            user.IsEmailConfirmed = true;
            user.OTPCode = null;
            user.OTPExpiry = null;

            var updateUser = await _userRepository.UpdateAsync(user);
            if (updateUser == null)
            {
                _logger.LogError("User verification unsuccessful");
                return new VerifyUserResponse
                {
                    Message = "User verification unsuccessful",
                    Status = false
                };
            }
            await _unitOfWork.SaveChangesAsync();
            return new VerifyUserResponse
            {
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Message = "User verification successful",
                Status = true

            };
        }

        public async Task<BaseResponse> PasswordResetAsync(string token, PasswordResetRequestModel request)
        {
            var claims = _identityService.ValidateToken(token);

            if(claims == null || !claims.Any())
    {
                return new BaseResponse { Message = "Invalid or expired token", Status = false };
            }

            var emailClaim = claims.SingleOrDefault(c => c.Type == "email");

            if (emailClaim == null)
            {
                return new BaseResponse { Message = "Invalid token: Email claim is missing", Status = false };
            }

            var email = emailClaim.Value;
            if (string.IsNullOrEmpty(email))
            {
                return new BaseResponse { Message = "Invalid token: Email is empty", Status = false };
            }

            // get user 
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null) return new BaseResponse { Message = "User not found", Status = false };

            // check if password match
            if (request.Password != request.ConfirmPassword) return new BaseResponse
            {
                Message = "password does not match",
                Status = false
            };

            (var result, var message) = ValidatePassword(request.Password);
            if (!result) return new BaseResponse { Message = message, Status = false };

            // Set password and password hash
            var hashSalt = Guid.NewGuid().ToString();
            var passwordHash =  _identityService.GetPasswordHash(request.Password, hashSalt);

            // update password
            user.ChangePassword(passwordHash, hashSalt);
            user.Modified = DateTime.UtcNow;

            //update database
            await _userRepository.UpdateAsync(user);

            await _unitOfWork.SaveChangesAsync();
            return new BaseResponse { Message = "Password reset successfully", Status = true };
        }

        public async Task<BaseResponse> ForgotPasswordAsync(ForgotPasswordRequestModel request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null) return new BaseResponse { Message = "User not found", Status = false };

            // generate token
            var token = _identityService.GenerateToken(user, Array.Empty<string>());
            // form link
            var resetLink = $"{_configuration.GetSection("Urls:BaseUrl").Value}/{_configuration.GetSection("Urls:PasswordReset").Value}{token}";

            // send mail
            var result = await _mailService.SendForgotPasswordMail(user.Email, user.Email, resetLink);
            if (!result)
            {
                _logger.LogWarning("Unable to send reset mail!");
                return new BaseResponse
                {
                    Message = "Unable to send reset mail!",
                    Status = false
                };
            }

            _logger.LogWarning($"A reset link has been sent to {request.Email}");
            return new BaseResponse
            {
                Message = $"A reset link has been sent to {request.Email}",
                Status = true
            };

        }
        private static (bool, string?) ValidatePassword(string password)
        {
            // Minimum length of password
            int minLength = 8;

            // Maximum length of password
            int maxLength = 50;

            // Check for null or empty password
            if (string.IsNullOrEmpty(password))
            {
                return (false, "Password cannot be null or empty.");
            }

            // Check length of password
            if (password.Length < minLength || password.Length > maxLength)
            {
                return (false, $"Password must be between {minLength} and {maxLength} characters long.");
            }

            // Check for at least one uppercase letter, one lowercase letter, and one digit
            bool hasUppercase = false;
            bool hasLowercase = false;
            bool hasDigit = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c))
                {
                    hasUppercase = true;
                }
                else if (char.IsLower(c))
                {
                    hasLowercase = true;
                }
                else if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
            }

            if (!hasUppercase || !hasLowercase || !hasDigit)
            {
                return (false, "Password must contain at least one uppercase letter, one lowercase letter, and one digit.");
            }

            // Check for any characters
            string invalidCharacters = @" !""#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";
            if (password.IndexOfAny(invalidCharacters.ToCharArray()) == -1)
            {
                return (false, "Password must contains one or more characters.");
            }

            // Password is valid
            return (true, null);
        }

        private string GenerateOTP()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

    }
}
