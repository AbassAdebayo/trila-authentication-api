using Domain.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts.Services
{
    public interface IIdentityService
    {
        string GetUserIdentity();

        string GenerateToken(User user, IEnumerable<string> roles);

        public IEnumerable<Claim> ValidateToken(string jwtToken);

        JwtSecurityToken GetClaims(string token);

        string GetClaimValue(string type);

        public string GetPasswordHash(string password, string salt);
    }
}
