using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  interface IAdminLogin
    {
        Task<LoginResultDto> Login(LoginDto rec);
        Task<string> ChangePassword(ChangePasswordDto rec, Int64 AdminID);
        Task<RepoResultDto> EditProfile(AdminProfileDto rec, Int64 AdminID);
        Task<AdminProfileDto> GetByID(Int64 AdminID);
       

    }
}
