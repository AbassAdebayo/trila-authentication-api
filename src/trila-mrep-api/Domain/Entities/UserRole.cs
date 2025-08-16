using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class UserRole : BaseEntity
    {
        public User User { get; set; }
        public Role Role { get; set; }
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }

        public UserRole() { }

        public UserRole(Guid userId, Guid roleId) 
        {
            UserId = userId;
            RoleId = roleId;
        }
    }
}
