using System;
using System.Collections.Generic;

namespace UserManagement.Responses
{
    public record RoleResponse(Guid Id, string Name, string? Description);
}
