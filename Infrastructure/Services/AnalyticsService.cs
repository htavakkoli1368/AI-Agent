using Application.Interfaces.Services;
using Infrastructure.Persistence;
using Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private const int MaxRows = 500;

        private readonly AppDbContext _dbContext;

        public AnalyticsService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<Dictionary<string, object?>>>
            ExecuteReadOnlyQueryAsync(
                string sql,
                CancellationToken cancellationToken = default)
        {
            ReadOnlySqlValidator.Validate(sql);

            var connection =  _dbContext.Database.GetDbConnection();

            var shouldCloseConnection =
                connection.State != System.Data.ConnectionState.Open;

            if (shouldCloseConnection)
                await connection.OpenAsync(cancellationToken);

            try
            {
                await using var command = connection.CreateCommand();

                command.CommandText = sql;
                command.CommandTimeout = 15;

                await using var reader =
                    await command.ExecuteReaderAsync(cancellationToken);

                var rows = new List<Dictionary<string, object?>>();

                while (await reader.ReadAsync(cancellationToken))
                {
                    if (rows.Count >= MaxRows)
                        break;

                    var row = new Dictionary<string, object?>(
                        StringComparer.OrdinalIgnoreCase);

                    for (var i = 0; i < reader.FieldCount; i++)
                    {
                        row[reader.GetName(i)] =
                            await reader.IsDBNullAsync(i, cancellationToken)
                                ? null
                                : reader.GetValue(i);
                    }

                    rows.Add(row);
                }

                return rows;
            }
            finally
            {
                if (shouldCloseConnection)
                    await connection.CloseAsync();
            }
        }
    }
}
