using System;
using Microsoft.Extensions.Configuration;
namespace PrajwalPortfolio.Services
{
    public sealed class PublicSite
    {
        public string Url { get; }
        public PublicSite(IConfiguration configuration)
        {
            var value = configuration["Portfolio:PublicUrl"];
            if (string.IsNullOrWhiteSpace(value)) return;
            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
                uri.AbsolutePath != "/" || !string.IsNullOrEmpty(uri.Query) ||
                !string.IsNullOrEmpty(uri.Fragment) || !string.IsNullOrEmpty(uri.UserInfo))
                throw new InvalidOperationException("Portfolio:PublicUrl must be an HTTPS origin, for example https://portfolio.example.com.");
            Url = uri.GetLeftPart(UriPartial.Authority);
        }
    }
}
