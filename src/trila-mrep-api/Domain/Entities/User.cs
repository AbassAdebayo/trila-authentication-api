using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User : BaseEntity
    {
        private Dictionary<Guid, UserRole> _userRoles = new();
        // EF
        public User()
        {
            Roles = new List<UserRole>();
        }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PasswordHash { get; private set; }
        public string? HashSalt { get; private set; }
        public string? OTPCode { get; set; }
        public DateTime? OTPExpiry { get; set; }
        public int? OTPAttempts { get; set; }
        public int? OTPResendCount { get; set; }
        public DateTime OTPLastRequest { get; set; }
        public DateTime OTPBlockUntil { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public string? ProfilePicture { get; set; }
        public OAuthProvider? OAuthProvider { get; set; }
        public Guid? OAuthId { get; set; }

        public IEnumerable<UserRole> Roles { get; set; }


        public User(Guid id, string? firstName = null, string? lastName = null, string? email = null, string? phoneNumber = null, string? passwordHash = null, string? hashSalt = null, string? profilePicture = null, Guid? oAuthId = null)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            PasswordHash = passwordHash;
            HashSalt = hashSalt;
            ProfilePicture = profilePicture;
            OAuthId = oAuthId;
        }

        public User(string? firstName = null, string? lastName = null, string? email = null, string? phoneNumber = null, string? passwordHash = null, string? hashSalt = null, string? profilePicture = null, Guid? oAuthId = null)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            PasswordHash = passwordHash;
            HashSalt = hashSalt;
            ProfilePicture = profilePicture;
            OAuthId = oAuthId;
        }

        public User(Guid id, string email)
        {
            Id = id;
            Email = email;
        }

        public void AddRole(Guid roleId)
        {
            if (!_userRoles.ContainsKey(roleId))
            {
                _userRoles.Add(roleId, new UserRole(Id, roleId));
            }
        }

        public void RemoveRole(Guid roleId)
        {
            _userRoles.Remove(roleId);
        }

        public bool HasRole(Guid roleId)
        {
            return _userRoles.ContainsKey(roleId);
        }

        public void ChangePassword(string passwordHasH, string hashSalt)
        {
            if (string.IsNullOrEmpty(passwordHasH))
                throw new ArgumentNullException(nameof(passwordHasH));

            if (string.IsNullOrEmpty(hashSalt))
                throw new ArgumentNullException(nameof(hashSalt));

            PasswordHash = passwordHasH;
            HashSalt = hashSalt;
        }

    }
}
