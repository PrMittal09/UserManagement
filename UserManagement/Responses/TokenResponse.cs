using System;
using System.Collections.Generic;

namespace UserManagement.Responses
{
    public record TokenResponse(string AccessToken, string RefreshToken);

}
