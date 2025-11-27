using System;
using System.Collections.Generic;

namespace UserManagement.Requests
{
    public record RoleCreateRequest(string Name, string? Description);
}
