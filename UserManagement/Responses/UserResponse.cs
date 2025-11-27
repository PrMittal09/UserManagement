using System;
using System.Collections.Generic;

namespace UserManagement.Responses
{
    public record UserResponse(Guid Id, string Username, string Email, IEnumerable<string> Roles);

}
