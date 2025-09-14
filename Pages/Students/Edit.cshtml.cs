using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FirstApp.Data;
using FirstApp.Models;

namespace FirstApp.Pages.Students
{
    public class EditModel : PageModel
    {
        private readonly SchoolContext _context;
        public EditModel(SchoolContext context) { _context = context; }

        [BindProperty]
        public Student Student { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.ID == id);
            if (student == null) return NotFound();
            Student = student;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var studentToUpdate = await _context.Students.FirstOrDefaultAsync(s => s.ID == Student.ID);
            if (studentToUpdate == null) return NotFound();

            studentToUpdate.LastName = Student.LastName;
            studentToUpdate.FirstMidName = Student.FirstMidName;
            studentToUpdate.EnrollmentDate = Student.EnrollmentDate;

            try
            {
                await _context.SaveChangesAsync();
                TempData["Status"] = "Student updated.";
                return RedirectToPage("./Index");
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError(string.Empty, "Unable to save. The record was modified by another user.");
                return Page();
            }
        }
    }
}
