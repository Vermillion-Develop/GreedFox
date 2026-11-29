using GreedFoxShared.SharedModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GreedFox.Services
{
    public static class LoginedUser
    {
        public static UserDTO? CurrentUser { get; set; } = null;
    }
}
