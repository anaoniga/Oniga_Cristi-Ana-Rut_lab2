using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Oniga_Cristi_Ana_Rut_lab2.Data;
using Oniga_Cristi_Ana_Rut_lab2.Models;
using Oniga_Cristi_Ana_Rut_lab2.Models.ViewModels;

namespace Oniga_Cristi_Ana_Rut_lab2.Pages.Categories
{
    public class CreateModel : PageModel
    {
        private readonly Oniga_Cristi_Ana_Rut_lab2.Data.Oniga_Cristi_Ana_Rut_lab2Context _context;

        public CreateModel(Oniga_Cristi_Ana_Rut_lab2.Data.Oniga_Cristi_Ana_Rut_lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Category Category { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Category.Add(Category);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
