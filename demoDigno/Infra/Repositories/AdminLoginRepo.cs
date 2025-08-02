using Infra.Database;
using Infra.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{

    public class AdminLoginRepo : IAdminLogin
    {
        DiagnoDB cntx;
       
        public AdminLoginRepo(DiagnoDB cntx)
        {
            this.cntx = cntx;
        }
        public async Task<string> ChangePassword(ChangePasswordDto rec, long AdminID)
        {
            var arec = await this.cntx.Admins.FindAsync(AdminID);
            if (arec.Password == rec.OldPassword)
            {
                arec.Password = rec.NewPassword;
                await this.cntx.SaveChangesAsync();
                return "Password Change Successfully!!";
            }
            else
            {
                return "Invalid Old Password";
            }
        }
       
        public async Task<RepoResultDto> EditProfile(AdminProfileDto rec, long AdminID)
        {
            RepoResultDto repoedit = new RepoResultDto();
            try
            {
                var oldrec = await this.cntx.Admins.FindAsync(AdminID); 
                if (oldrec != null)
                {
                    oldrec.AdminMobile = rec.AdminMobile; 
                    oldrec.AdminAddress = rec.Address; 
                    await this.cntx.SaveChangesAsync();
                    repoedit.IsSuccess = true;
                    repoedit.Message = "Profile Updated Successfully";
                }
                else
                {
                    repoedit.IsSuccess = false;
                    repoedit.Message = "Admin not found!";
                }
            }
            catch (Exception ex)
            {
                repoedit.IsSuccess = false;
                repoedit.Message = ex.Message; 
            }
            return repoedit;
        }


        public async Task<AdminProfileDto> GetByID(long AdminID)
        {
            var rec = from t in this.cntx.Admins
                      where t.AdminID == AdminID
                      select new AdminProfileDto
                      {
                          Address = t.AdminAddress,
                          AdminMobile = t.AdminMobile,

                      };
            return await rec.FirstOrDefaultAsync();
        }


        public async Task<LoginResultDto> Login(LoginDto rec)
        {
            LoginResultDto res = new LoginResultDto();
            var arec = await this.cntx.Admins.SingleOrDefaultAsync(p => p.AdminEmail == rec.AdminEmail && p.Password == rec.Password);
            if (arec != null)
            {
                res.IsSuccess = true;
                res.LoggedInID = arec.AdminID;
                res.LoggedName = arec.FirstName;
            }
            else
            {
                res.IsSuccess = false;
            }
            return res;

        }


    }
}



