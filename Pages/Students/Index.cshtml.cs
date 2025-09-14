using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FirstApp.Data;
using FirstApp.Models;

namespace FirstApp.Pages.Students
{
    public class IndexModel : PageModel
    {
        private readonly SchoolContext _context;
        public IndexModel(SchoolContext context) { _context = context; }

        public List<Student> Students { get; private set; } = new();

        public async Task OnGetAsync()
        {
            Students = await _context.Students.AsNoTracking().OrderBy(s => s.LastName).ToListAsync();
        }
    }
}
