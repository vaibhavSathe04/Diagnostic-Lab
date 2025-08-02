using Core;
using Infra.Database;
using Infra.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{

    public class EmployeeLogin : IEmployeeLogin
    {
        DiagnoDB cntx;
       
        public EmployeeLogin(DiagnoDB cntx)
        {
            this.cntx = cntx;
        }
        public async Task<string> ChangePassword(ChangePasswordDto rec, long EmployeeID)
        {
            var arec = await this.cntx.Employees.FindAsync(EmployeeID);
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
       
        public async Task<RepoResultDto> EditProfile(Employee rec, long EmployeeID)
        {
            RepoResultDto repoedit = new RepoResultDto();
            try
            {
                var oldrec = await this.cntx.Employees.FindAsync(EmployeeID); 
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

        

        public async Task<Employee> GetByID(long EmployeeID)
        {
            var rec = from t in this.cntx.Employees
                      where t.EmployeeID == EmployeeID
                      select new Employee
                      {
                          Address = t.Address,
                          MobileNo = t.MobileNo,

                      };
            return await rec.FirstOrDefaultAsync();
        }


        public async Task<LoginResultDto> Login(LoginDtoNew rec)
        {
            LoginResultDto res = new LoginResultDto();
            var arec = await this.cntx.Employees.SingleOrDefaultAsync(p => p.EmailID == rec.EmailID && p.Password == rec.Password);
            if (arec != null)
            {
                res.IsSuccess = true;
                res.LoggedInID = arec.EmployeeID;                     
                res.LoggedName = arec.FirstName;
                res.DiagnosticCenterID = arec.DiagnoCenterID;
            }
            else
            {
                res.IsSuccess = false;
            }
            return res;

        }

        Task IEmployeeLogin.login(LoginDtoNew rec)
        {
            return Login(rec);
        }
    }
}



