using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using PrajwalPortfolio.Services;

namespace PrajwalPortfolio.Controllers
{
    [ApiController]
    [Route("api/portfolio")]
    public sealed class PortfolioApiController : ControllerBase
    {
        private readonly PortfolioRepository _repository;
        private readonly IWebHostEnvironment _environment;

        public PortfolioApiController(PortfolioRepository repository, IWebHostEnvironment environment)
        {
            _repository = repository;
            _environment = environment;
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Get()
        {
            // The portfolio, editor, and PDF all read from the same profile repository.
            var profile = _repository.GetProfile();
            var address = HttpContext.Connection.RemoteIpAddress;
            return Ok(new
            {
                profile.Name,
                profile.Title,
                profile.Location,
                profile.Email,
                profile.GitHub,
                profile.LinkedIn,
                profile.Introduction,
                profile.Highlights,
                profile.Skills,
                profile.Experience,
                profile.Projects,
                profile.Education,
                profile.Certifications,
                profile.Achievements,
                profile.Languages,
                CanEdit = _environment.IsDevelopment() && address != null && IPAddress.IsLoopback(address)
            });
        }
    }
}
