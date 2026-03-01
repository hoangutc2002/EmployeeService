using EmployeeService.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Application.Interfaces
{
    public interface IJwtTokenService
    {
        AuthResponse CreateToken(string userId, string userName, string email);
    }
}
