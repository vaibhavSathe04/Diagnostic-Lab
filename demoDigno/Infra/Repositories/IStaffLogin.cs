using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  interface IStaffLogin
    {
        Task<LoginResultDto> Login(LoginDtoNew rec);
        Task<string> ChangePassword(ChangePasswordDto rec, Int64 StaffID);
        Task<RepoResultDto> EditProfile(Staff rec, Int64 StaffID);
        Task<Staff> GetByID(Int64 StaffID);
        Task login(LoginDtoNew rec);

    }
}
