using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyFirstApp.Data;
using MyFirstApp.Models;


namespace MyFirstApp.Pages;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    //// Jis Pizza ko edit karna hai, usse yahan store karenge

    ///[BindProperty] ka matlab hai ki ye property HTML form ke data se bind hogi
    [BindProperty]
    public Pizza Pizza { get; set; }
    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }
     
    //1. Data lana Read 
    public void OnGet(int id )
    {
        //Database mei id se dhundo 
        Pizza = _context.Pizzas.Find(id);
    }

    public IActionResult OnPost()
    {
        //EF Core ka magic : Ye samajh jayega ki ye purana record hai aur update kar dega 
        _context.Pizzas.Update(Pizza);
        _context.SaveChanges();

        //Wapas List par bhej do 
        return RedirectToPage("/Orders");
    }

    
}
