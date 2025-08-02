 using Core;
using Core.Enums;
using Infra.Database;
using Infra.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Infra.Repositories
{
    public  class TestRepo :ITestRepo
    {
        DiagnoDB dB;
        public TestRepo(DiagnoDB dB)
        {
            this.dB = dB;
        }

        public async Task<List<Test>> GetAll()
        {
            return await this.dB.Tests.ToListAsync();
        }

        public async Task<RepoResultDto> Insert(TestDto rec)
        {
            using var transaction = await dB.Database.BeginTransactionAsync();
            try
            {
                var test = new Test
                {
                    TestName = rec.TestName,
                    TestDescription = rec.TestDescription,
                    TestReportNote = rec.TestReportNote,
                    Charges = rec.Charges,
                    TestGroupID = rec.TestGroupID,
                    UnitID = rec.UnitID,
                    DaignosticCenterID = rec.DiagnosticCenterID
                };

                await dB.Tests.AddAsync(test);

                var ts = new TestStandardValue
                {
                    ValueType = rec.ValueType,
                    FirstValue = rec.FirstValue,
                    LastValue = (decimal)(rec.ValueType == ValueTypeEnum.Ramge ? rec.LastValue : 0)
                };

               test.TestStandardValues.Add(ts);

                await dB.SaveChangesAsync();

                await transaction.CommitAsync();

                return new RepoResultDto
                {
                    IsSuccess = true,
                    Message = "Insert Successful!"
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new RepoResultDto
                {
                    IsSuccess = false,
                    Message = $"Insert Failed: {ex.Message}"
                };
            }
        }

        public async Task<RepoResultDto> Update(TestDto dto)
        {
            using var transaction = await dB.Database.BeginTransactionAsync();
            try
            {
                var existingTest = await dB.Tests
                    .Include(t => t.TestStandardValues)
                    .FirstOrDefaultAsync(t => t.TestID == dto.TestID);

                if (existingTest == null)
                {
                    return new RepoResultDto { IsSuccess = false, Message = "Test not found." };
                }

                existingTest.TestName = dto.TestName;
                existingTest.TestDescription = dto.TestDescription;
                existingTest.TestReportNote = dto.TestReportNote;
                existingTest.Charges = dto.Charges;
                existingTest.TestGroupID = dto.TestGroupID;
                existingTest.UnitID = dto.UnitID;

                dB.TestStandardValues.RemoveRange(existingTest.TestStandardValues);

                existingTest.TestStandardValues = new List<TestStandardValue>
        {
            new TestStandardValue
            {
                ValueType = dto.ValueType,
                FirstValue = dto.FirstValue,
                LastValue = (dto.ValueType == ValueTypeEnum.Ramge ? dto.LastValue ?? 0 : 0)
            }
        };

                await dB.SaveChangesAsync();
                await transaction.CommitAsync();

                return new RepoResultDto { IsSuccess = true, Message = "Update Successful!" };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new RepoResultDto { IsSuccess = false, Message = $"Update Failed: {ex.Message}" };
            }
        }

        public async Task<TestDto> GetById(long id)
        {
            var test = await dB.Tests
                .Include(t => t.TestStandardValues)
                .FirstOrDefaultAsync(t => t.TestID == id);

            if (test == null) return null;

            var tsVal = test.TestStandardValues.FirstOrDefault();

            return new TestDto
            {
                TestID = test.TestID,
                TestName = test.TestName,
                TestDescription = test.TestDescription,
                TestReportNote = test.TestReportNote,
                Charges = test.Charges,
                TestGroupID = test.TestGroupID,
                
                UnitID = test.UnitID,
               
                DiagnosticCenterID = test.DaignosticCenterID,
                ValueType = tsVal?.ValueType ?? ValueTypeEnum.Single,
                FirstValue = tsVal?.FirstValue ?? 0,
                LastValue = tsVal?.LastValue
            };
        }

        public async Task<RepoResultDto> Delete(long id)
        {
            using var transaction = await dB.Database.BeginTransactionAsync();
            try
            {
                var test = await dB.Tests
                    .Include(t => t.TestStandardValues)
                    .FirstOrDefaultAsync(t => t.TestID == id);

                if (test == null)
                    return new RepoResultDto { IsSuccess = false, Message = "Test not found." };

                
                dB.TestStandardValues.RemoveRange(test.TestStandardValues);

                dB.Tests.Remove(test);

                await dB.SaveChangesAsync();
                await transaction.CommitAsync();

                return new RepoResultDto { IsSuccess = true, Message = "Delete Successful!" };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new RepoResultDto { IsSuccess = false, Message = $"Delete Failed: {ex.Message}" };
            }
        }

    }
}