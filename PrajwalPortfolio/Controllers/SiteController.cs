using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using PrajwalPortfolio.Services;
namespace PrajwalPortfolio.Controllers
{
    public class SiteController : Controller
    {
        private readonly PublicSite _site;
        public SiteController(PublicSite site) => _site = site;
        [HttpGet("/robots.txt")]
        public IActionResult Robots() => Content("User-agent: *\nDisallow: /Resume/\nDisallow: /health\n" +
            (_site.Url == null ? "" : "Sitemap: " + _site.Url + "/sitemap.xml\n"), "text/plain");
        [HttpGet("/sitemap.xml")]
        public IActionResult Sitemap()
        {
            if (_site.Url == null) return NotFound();
            XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
            return Content(new XElement(ns + "urlset",
                new XElement(ns + "url", new XElement(ns + "loc", _site.Url + "/")),
                new XElement(ns + "url", new XElement(ns + "loc", _site.Url + "/engineering.html")))
                .ToString(), "application/xml");
        }
    }
}
