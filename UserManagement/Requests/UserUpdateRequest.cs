using System;
using System.Collections.Generic;

namespace UserManagement.Requests
{
    public record UserUpdateRequest(string? Email, string? Password, IEnumerable<Guid>? RoleIds);
}
