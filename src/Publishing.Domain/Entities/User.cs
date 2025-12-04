using Publishing.Domain.Common.Common;
using Publishing.Domain.Entities;
using Publishing.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Publishing.Domain.Common.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }

        public UserRole Role { get; set; }

        public ICollection<Skill> Skills { get; set; }
    }
}
