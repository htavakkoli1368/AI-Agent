using Application.DTOs.Analytics;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;

        public AnalyticsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [HttpPost("query")]
        public async Task<IActionResult> ExecuteQuery(
            [FromBody] SqlQueryRequest request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Sql))
                return BadRequest("SQL query is required.");

            try
            {
                var rows = await _analyticsService
                    .ExecuteReadOnlyQueryAsync(
                        request.Sql,
                        cancellationToken);

                return Ok(new SqlQueryResponse(rows));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
