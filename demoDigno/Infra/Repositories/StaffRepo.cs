using Core;
using Infra.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  class StaffRepo:GenericRepo<Staff>,IStaffRepo
    {
        DiagnoDB dB;
        public StaffRepo(DiagnoDB dB):base(dB) 
        {
            this.dB = dB;
        }

        public async Task<Staff> GetById(long staffId)
        {
            return await dB.Staffs.FirstOrDefaultAsync(s => s.StaffID == staffId);
        }

    }
}
