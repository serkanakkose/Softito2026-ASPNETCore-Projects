using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorProject.Pages.Pdf
{
    [Authorize]
    public class IndexModel : PageModel
    {
        public void OnGet() { }
    }
}
