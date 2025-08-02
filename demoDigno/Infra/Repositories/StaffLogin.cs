using Core;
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
    public class StaffLogin : IStaffLogin
    {
        DiagnoDB cntx;
        public StaffLogin(DiagnoDB cntx)
        {
            this.cntx = cntx;
        }
        public async Task<string> ChangePassword(ChangePasswordDto rec, long StaffID)
        {
            var arec = await this.cntx.Staffs.FindAsync(StaffID);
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

        public async Task<RepoResultDto> EditProfile(Staff rec, long StaffID)
        {
            RepoResultDto repoedit = new RepoResultDto();
            try
            {
                var oldrec = await this.cntx.Staffs.FindAsync(StaffID);
                if (oldrec != null)
                {
                    oldrec.MobileNo = rec.MobileNo;
                    oldrec.Address = rec.Address;
                    await this.cntx.SaveChangesAsync();
                    repoedit.IsSuccess = true;
                    repoedit.Message = "Profile Updated Successfully";
                }
                else
                {
                    repoedit.IsSuccess = false;
                    repoedit.Message = " not found!";
                }
            }
            catch (Exception ex)
            {
                repoedit.IsSuccess = false;
                repoedit.Message = ex.Message;
            }
            return repoedit;
        }



        public async Task<Staff> GetByID(long StaffID)
        {
            var rec = from t in this.cntx.Staffs
                      where t.StaffID == StaffID
                      select new Staff
                      {
                          Address = t.Address,
                          MobileNo = t.MobileNo,

                      };
            return await rec.FirstOrDefaultAsync();
        }


        public async Task<LoginResultDto> Login(LoginDtoNew rec)
        {
            LoginResultDto res = new LoginResultDto();
            var arec = await this.cntx.Staffs.SingleOrDefaultAsync(p => p.EmailID == rec.EmailID && p.Password == rec.Password);
            if (arec != null)
            {
                res.IsSuccess = true;
                res.LoggedInID = arec.StaffID;
                res.LoggedName = arec.FirstName;
               
            }
            else
            {
                res.IsSuccess = false;
            }
            return res;

        }

        Task IStaffLogin.login(LoginDtoNew rec)
        {
            return Login(rec);
        }
    }
}



