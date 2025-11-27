using System;
using System.Collections.Generic;

namespace UserManagement.Requests
{
    public record LoginRequest(string UsernameOrEmail, string Password);
}
