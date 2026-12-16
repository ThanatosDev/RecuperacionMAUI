using RecuperaciónMAUI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RecuperaciónMAUI.Services
{
    public interface IUserService
    {
        Task<User?> PostLoginAsync(Login login);
    }
}
