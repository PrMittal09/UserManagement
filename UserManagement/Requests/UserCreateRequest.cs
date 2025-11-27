using System;
using System.Collections.Generic;

namespace UserManagement.Requests
{
    public record UserCreateRequest(string Username, string Email, string Password, IEnumerable<Guid>? RoleIds);
}
