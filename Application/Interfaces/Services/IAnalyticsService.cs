using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface IAnalyticsService
    {
        Task<IReadOnlyList<Dictionary<string, object?>>>
        ExecuteReadOnlyQueryAsync(string sql,CancellationToken cancellationToken = default);
    }
}
