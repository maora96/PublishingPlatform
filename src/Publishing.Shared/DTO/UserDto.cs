using System;
using System.Collections.Generic;
using System.Text;

namespace Publishing.Shared.DTO
{
    public record UserDto(Guid Id, string Name, string Email);
}
