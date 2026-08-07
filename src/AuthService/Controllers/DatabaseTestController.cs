using AuthService.Infrastructure.Database;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseTestController : ControllerBase
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public DatabaseTestController(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        [HttpGet]
        public Task<ActionResult> TestConnection()
        {
            using var connection = _connectionFactory.CreateConnection();

            try
            {
                connection.Open();
                var result = connection.QuerySingle<int>("SELECT 1");
                return Task.FromResult<ActionResult>(Ok(new { Success = true, Result = result }));
            }
            catch (Exception ex)
            {
                return Task.FromResult<ActionResult>(StatusCode(500, new { Success = false, Error = ex.Message }));
            }
        }
    }
}
