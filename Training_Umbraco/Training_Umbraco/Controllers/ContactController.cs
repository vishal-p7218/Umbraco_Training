using Microsoft.AspNetCore.Mvc;
using Training_Umbraco.Models;

namespace Training_Umbraco.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost,IgnoreAntiforgeryToken]
        public async Task<JsonResult> Submit(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Please fill in all required fields correctly." });
            }

            try
            {
                await Task.Delay(100);

                return Json(new { success = true, message = "Your message has been sent successfully. Thank you!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while sending your message. Please try again." });
            }
        }
    }
}