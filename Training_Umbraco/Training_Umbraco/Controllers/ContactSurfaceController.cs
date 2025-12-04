using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Polly;
using System.Linq;
using System.Threading.Tasks;
using Training_Umbraco.Models;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Web.Common;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Cms.Web.Website.Controllers;
using static Umbraco.Cms.Core.Constants.HttpContext;
using ContentModels = Umbraco.Cms.Web.Common.PublishedModels;

namespace Training_Umbraco.Controllers
{
    public class ContactSurfaceController : SurfaceController
    {
        private readonly IUmbracoContextAccessor _contextAccessor;
        private readonly UmbracoHelper _umbracoHelper;

        public ContactSurfaceController(
            IUmbracoContextAccessor umbracoContextAccessor,
            IUmbracoDatabaseFactory databaseFactory,
            ServiceContext services,
            AppCaches appCaches,
            IProfilingLogger profilingLogger,
            IPublishedUrlProvider publishedUrlProvider,
            UmbracoHelper umbracoHelper)
            : base(umbracoContextAccessor, databaseFactory, services, appCaches, profilingLogger, publishedUrlProvider)
        {
            _contextAccessor = umbracoContextAccessor;
            _umbracoHelper = umbracoHelper;
        }

        [HttpPost]
        public IActionResult Submit(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Please fill in all required fields correctly." });
            }

            try
            {
                return Json(new { success = true, message = "Your message has been sent successfully. Thank you!" });
            }
            catch
            {
                return Json(new { success = false, message = "An error occurred while sending your message. Please try again." });
            }
        }

        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return Redirect("/");
            }

            return Redirect("/");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return Redirect("/login");
        }

        [HttpGet]
        public IActionResult GetAllServices()
        {
            var ctx = _contextAccessor.GetRequiredUmbracoContext();

            var root = ctx.Content?.GetAtRoot()?.FirstOrDefault();
            if (root == null) return Json(new { success = false });

            var servicesPage = root.DescendantsOfType("services").FirstOrDefault();
            if (servicesPage == null) return Json(new { success = false });

            var items = servicesPage.Value<IEnumerable<IPublishedElement>>("servicesList");

            var list = items?.Select(x => new
            {
                title = x.Value<string>("title"),
                description = x.Value<string>("description"),
                icon = x.Value<string>("icon")
            });

            return Json(list);
        }

        [HttpGet]
        public IActionResult SearchServices(string q)
        {
            var ctx = _contextAccessor.GetRequiredUmbracoContext();

            var root = ctx.Content?.GetAtRoot()?.FirstOrDefault();
            if (root == null) return Json(new { success = false });

            var servicesPage = root.DescendantsOfType("services").FirstOrDefault();
            if (servicesPage == null) return Json(new { success = false });

            var items = servicesPage?.Value<IEnumerable<IPublishedElement>>("servicesList");

            var filtered = items?
                .Where(x =>
                    x.Value<string>("title")?.ToLower().Contains(q.ToLower()) == true ||
                    x.Value<string>("description")?.ToLower().Contains(q.ToLower()) == true
                )
                .Select(x => new
                {
                    title = x.Value<string>("title"),
                    description = x.Value<string>("description"),
                    icon = x.Value<string>("icon")
                });

            return Json(filtered);
        }

    }
}
