using Api.Filters;
using Application.Interfaces.Services;
using Application.Models;
using Application.Models.User;
using Domain.Contracts.Repositories;
using Domain.Contracts.Services;
using Domain.Entities;
using Infrastructure.Repositories;
using Infrastructure.Services.Identity.Oauth.Google;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;
        private readonly IIdentityService _identityService;
        private readonly UserManager<User> _userManager;
        private readonly IUserService _userService;
        private readonly IGoogleService _googleService;

        public AuthController(IConfiguration configuration, ILogger<AuthController> logger, IIdentityService identityService,
            IUserService userService, UserManager<User> userManager, IGoogleService googleService)
        {
            _configuration = configuration;
            _logger = logger;
            _identityService = identityService;
            _userService = userService;
            _userManager = userManager;
            _googleService = googleService;
        }

        [HttpPost("register")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(BaseResponse))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest, Type = typeof(ValidationResultModel))]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized, Type = typeof(BaseResponse))]
        public async Task<IActionResult> RegisterUserAsync([FromBody] RegisterUserRequestModel request)
        {
            var response = await _userService.RegisterUserAsync(request);
            return Ok(response);
        }

        [HttpPost("setup-account/{email}")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(BaseResponse))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest, Type = typeof(ValidationResultModel))]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized, Type = typeof(BaseResponse))]
        public async Task<IActionResult> SetUpUserAccountAsync([FromRoute] string email, [FromBody] SetUpUserAccountRequestModel request)
        {
            var response = await _userService.SetUpUserAccountAsync(email, request);
            return Ok(response);
        }

        [HttpPost("verify-user/{email}")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(BaseResponse))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest, Type = typeof(ValidationResultModel))]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized, Type = typeof(BaseResponse))]
        public async Task<IActionResult> VerifyUser([FromRoute] string email, [FromBody] VerifyUserRequestModel request)
        {
            var response = await _userService.VerifyUserAsync(email, request);
            return Ok(response);
        }

        [HttpPost("Login")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(LoginResponseModel))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest, Type = typeof(ValidationResultModel))]
        public async Task<IActionResult> Login([FromBody] LoginRequestModel request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user != null)
            {

                var isValidPassword = await _userManager.CheckPasswordAsync(user, $"{request.Password}{user.HashSalt}");
                if (!isValidPassword)
                {
                    var failedResponse = new BaseResponse
                    {
                        Message = "Incorrect email or password",
                        Status = false
                    };
                    return BadRequest(failedResponse);
                }

                if (!user.IsEmailConfirmed)
                {
                    var unverifiedResponse = new BaseResponse
                    {
                        Message = "This user has not been verified!",
                        Status = false
                    };
                    return BadRequest(unverifiedResponse);
                }

                var roles = await _userManager.GetRolesAsync(user);
                var token = _identityService.GenerateToken(user, roles);
                var expiry = DateTimeOffset.UtcNow.AddMinutes(Convert.ToInt32(_configuration.GetValue<string>("JwtTokenSettings:TokenExpiryPeriod")));
                var tokenResponse = new LoginResponseModel
                {
                    Message = "Login Successful",
                    Status = true,
                    Data = new LoginResponseData
                    {
                        UserId = user.Id,
                        Roles = roles,
                        Email = user.Email ?? string.Empty,
                        FirstName = user.FirstName ?? string.Empty,
                        LastName = user.LastName ?? string.Empty,
                        Token = token,


                    }
                };

                Response.Headers.Add("Token", token);
                Response.Headers.Add("TokenExpiry", expiry.ToUnixTimeMilliseconds().ToString());
                Response.Headers.Add("Access-Control-Expose-Headers", "Token,TokenExpiry");
                return Ok(tokenResponse);
            }
            var response = new BaseResponse
            {
                Message = "Incorrect email or password",
                Status = false
            };
            return BadRequest(response);
        }

        [HttpPost("token")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(BaseResponse))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest, Type = typeof(ValidationResultModel))]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized, Type = typeof(BaseResponse))]
        public async Task<IActionResult> Token([FromBody] CreateTokenRequestModel model)
        {
            var response = await _userService.CreateToken(model);
            if (response is null) return BadRequest(response);

            // set epiry to token and add to header
            var token = response.Data.Token;
            var expiry = DateTimeOffset.UtcNow.AddMinutes(Convert.ToInt32(_configuration.GetValue<string>("JwtTokenSettings:TokenExpiryPeriod")));
            Response.Headers.Add("Token", token);
            Response.Headers.Add("TokenExpiry", expiry.ToUnixTimeMilliseconds().ToString());
            Response.Headers.Add("Access-Control-Expose-Headers", "Token,TokenExpiry");
            return Ok(response);
        }

        [HttpPost("forgotpassword")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(BaseResponse))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest, Type = typeof(ValidationResultModel))]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized, Type = typeof(BaseResponse))]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestModel request)
        {
            var response = await _userService.ForgotPasswordAsync(request);
            return response.Status ? Ok(response) : BadRequest(response);
        }

        [HttpPost("passwordreset/{token}")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(BaseResponse))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest, Type = typeof(ValidationResultModel))]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized, Type = typeof(BaseResponse))]
        public async Task<IActionResult> PasswordReset([FromRoute] string token, [FromBody] PasswordResetRequestModel request)
        {
            var response = await _userService.PasswordResetAsync(token, request);
            return response.Status ? Ok(response) : BadRequest(response);
        }

        [HttpGet("google-login")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(BaseResponse))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest, Type = typeof(ValidationResultModel))]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized, Type = typeof(BaseResponse))]
        public async Task<IActionResult> GoogleLogin()
        {
            var redirectUrl = Url.Action(nameof(GoogleResponse), "Auth", null, Request.Scheme);
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("signin-google")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(BaseResponse))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest, Type = typeof(ValidationResultModel))]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized, Type = typeof(BaseResponse))]
        public async Task<IActionResult> GoogleResponse()
        {
            var response = await _googleService.GoogleResponse();
            return response != null ? Ok(response) : BadRequest(response);
        }
    }
}
