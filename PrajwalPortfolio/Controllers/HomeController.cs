using System.Diagnostics;
using System.IO;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using PrajwalPortfolio.Models;
using PrajwalPortfolio.Services;

namespace PrajwalPortfolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly PortfolioRepository _repository;

        private readonly IWebHostEnvironment _environment;
        private readonly PublicSite _site;

        public HomeController(PortfolioRepository repository, IWebHostEnvironment environment, PublicSite site)
        {
            _repository = repository;
            _environment = environment;
            _site = site;
        }

        public IActionResult Index()
        {
            // Angular produces this shell. ASP.NET Core serves it at the original homepage URL.
            var indexPath = Path.Combine(_environment.WebRootPath, "portfolio", "index.html");
            if (System.IO.File.Exists(indexPath))
            {
                const string marker = "<meta name=\"portfolio-canonical-marker\" content=\"replace-on-server\">";
                var canonical = _site.Url == null
                    ? string.Empty
                    : "<link rel=\"canonical\" href=\"" + HtmlEncoder.Default.Encode(_site.Url + "/") + "\">";
                var html = System.IO.File.ReadAllText(indexPath).Replace(marker, canonical);
                return Content(html, "text/html; charset=utf-8");
            }

            // The legacy homepage also works for back-end-only development before building Angular.
            return View(_repository.GetProfile());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current != null ? Activity.Current.Id : HttpContext.TraceIdentifier });
        }
    }
}
