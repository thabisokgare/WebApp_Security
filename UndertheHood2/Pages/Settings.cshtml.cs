using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace UndertheHood2.Pages
{
    [Authorize(Policy = "AdminOnly")]
    public class IndModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
