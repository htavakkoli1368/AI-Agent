using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Analytics
{
    public sealed record SqlQueryResponse(IReadOnlyList<Dictionary<string, object?>> Rows);
}
