using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;

namespace my_books.Pages
{
    public class PrivacyModel : PageModel
    {
        public void OnGet()
        {
            string dateTime = DateTime.Now.ToString("d", new CultureInfo("en-US"));
            ViewData["TimeStamp"] = dateTime;
        }
    }

}
