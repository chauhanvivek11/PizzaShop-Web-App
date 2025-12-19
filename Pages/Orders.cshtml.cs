using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyFirstApp.Models;
using MyFirstApp.Data;

namespace MyFirstApp.Pages;

public class OrdersModel : PageModel
{
    // 1. Manager ka variable
    private readonly ApplicationDbContext _context;

    // 2. Data store karne ke liye List
    public List<Pizza> PizzaList { get; set; } = new List<Pizza>();

    // 3. Constructor: Ye automatic database connection maangta hai
    // 3. Constructor (Dependency Injection)
    public OrdersModel(ApplicationDbContext context)
    {
        _context = context;
    }

    //4. OnGet: Jab page load ho, tab database se pizzas nikal kar list mein daal do
    // 4. Jab page load hoga (OnGet), tab data fetch karenge
    public void OnGet()
    {
        // Database se saare pizzas nikal kar PizzaList mein daal do
        // Manager se kaha: "Saare Pizzas ki list de do"
        PizzaList = _context.Pizzas.ToList();
    }

    // 2. DELETE: Order delete karne ke liye
    // Iska naam 'OnPostDelete' hai, toh HTML mein handler="Delete" likhna padega
    public IActionResult OnPostDelete(int id)
    {
        // Pehle database mein dhundo ki ye pizza hai bhi ya nahi?
        var pizzaToDelete = _context.Pizzas.Find(id);
        if(pizzaToDelete != null)
        {
            // Pizza mil gaya, ab use database se hatao
            _context.Pizzas.Remove(pizzaToDelete);

            // Changes ko database mein save karo
            _context.SaveChanges();
        }

        //// Delete hone ke baad page refresh karo taaki list update ho jaye
        return RedirectToPage();

    }












}
