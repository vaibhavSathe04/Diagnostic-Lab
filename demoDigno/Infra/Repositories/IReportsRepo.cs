using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public interface IReportsRepo
    {
        List<CollectionReportDto> GetCollectionReportByDate(DateTime date);
        List<PendingReportDto> GetPendingReports();
        List<CollectionByCenterReportDto> GetCenterWiseCollection();
        List<CenterCollectionDto> GetCentralizedCollection(Int64 centerId, DateTime fromDate, DateTime toDate);
    }
}
