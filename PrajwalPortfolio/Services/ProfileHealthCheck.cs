using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
namespace PrajwalPortfolio.Services
{
    public sealed class ProfileHealthCheck : IHealthCheck
    {
        private readonly PortfolioRepository _repository;
        public ProfileHealthCheck(PortfolioRepository repository) => _repository = repository;
        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var profile = _repository.GetProfile();
                return Task.FromResult(string.IsNullOrWhiteSpace(profile.Name)
                    ? HealthCheckResult.Unhealthy("Profile name is missing.") : HealthCheckResult.Healthy());
            }
            catch (Exception error)
            {
                return Task.FromResult(HealthCheckResult.Unhealthy("Profile cannot be read.", error));
            }
        }
    }
}
