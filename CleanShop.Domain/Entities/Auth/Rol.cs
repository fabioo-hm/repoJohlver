using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities.Auth
{
    public class Rol : BaseEntity
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public ICollection<UserMember> UsersMembers { get; set; } = new HashSet<UserMember>();
        public ICollection<UserMemberRol> UserMemberRoles { get; set; }
    }
}