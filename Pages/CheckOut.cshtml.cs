using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyFirstApp.Pages;

    public class CheckOutModel : PageModel
{
    //properties banao aur OnGet mein data receive karo.
    // 1. Data store karne ke liye variables
    public string PizzaType { get; set; } = "";
    public string PizzaName { get; set; } = "";


    // 2. OnGet ab arguments accept karega (Automatic Binding)
    public void OnGet(string pizzaType, string pizzaName)
    {
        // URL se data nikal kar variables mein daal diya
        PizzaType = pizzaType;
        PizzaName = pizzaName;
    }
}
