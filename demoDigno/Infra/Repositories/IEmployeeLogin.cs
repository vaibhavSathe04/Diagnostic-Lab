using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  interface IEmployeeLogin
    {
        Task<LoginResultDto> Login(LoginDtoNew rec);
        Task<string> ChangePassword(ChangePasswordDto rec, Int64 EmployeeID);
        Task<RepoResultDto> EditProfile(Employee rec, Int64 EmployeeID);
        Task<Employee> GetByID(Int64 EmployeeID);
        Task login(LoginDtoNew rec);
    }
}
