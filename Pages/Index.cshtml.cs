using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyFirstApp.Data;// Zaroori: Database connection ke liye
using MyFirstApp.Models; //Zaroori ; pizzzza model k liye



namespace MyFirstApp.Pages;

public class IndexModel : PageModel
{
    //1. Database Manager ka variable
    private readonly ApplicationDbContext _context;

    // 2. Constructor: Ye automatic database connection maangta hai
    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }







    [BindProperty]
    [StringLength(50, MinimumLength=3, ErrorMessage="Kam se Kam 3 letters likhne hogei ")]
    [Required(ErrorMessage ="Pizza TYpe Btana Zarurri hai ")]
    public string PizzaType { get; set; } = "";
   



    [BindProperty]
    //[Required]: Ye rule set karta hai ki field khali nahi ho sakta.
    [Required(ErrorMessage ="Pizza ka Name Btana Zaruri hai ")]
    // Naya Rule: Maximum 50 letters, Minimum 3 letters //50: Ye maximum limit hai. Koi 1000 page ki kahani paste nahi kar payega //MinimumLength = 3: Agar user ne "Yo" ya "A" likha, toh error aayega.
    [StringLength(50,MinimumLength =3, ErrorMessage ="Kam se kam 3 letters likhne hongei!")]
    public string PizzaName { get; set; } = "";


    public void OnGet()
    {

    }


    public IActionResult OnPost()
    {
        // Check karo ki rules follow hue ya nahi
        if (!ModelState.IsValid)
        {
            // if (!ModelState.IsValid): OnPost ke andar humne check lagaya. Agar form mein galti hai, toh hum aage nahi badhenge, wapas wahi page bhej denge.
            // Agar form galat hai, toh wahi page wapas dikha do (errors ke saath)
            return Page(); //Agar galti hai , to yehi page dikhao
        }


        // 3. CREATE OPERATION (Data Save karna)
        // Hum ek naya Pizza object bana rahe hain database ke liye
        var newPizza = new Pizza
        {
            Name = PizzaType,     // User ne jo type bhara (e.g., Cheese)
            Size = "Large",       // Abhi ke liye default maan lete hain
            Price = 299,          // Default price
            IsGlutenFree = false
        };
        // Manager ko bolo: "Isse list mein likh lo"
        _context.Pizzas.Add(newPizza);

        // Manager ko bolo: "Register band karke save kar do"
        _context.SaveChanges();



        // Hum PizzaType aur PizzaName ko saath mein bhej rahe hain Humein Index page se Checkout page tak data pass karna hoga. Hum use karenge URL Parameters (Query Strings). 
        return RedirectToPage("/CheckOut" , new {pizzaType = PizzaType , pizzaName= PizzaName}); //ye humei checkout page pe le jayega ,, agar sab shi chla tab 

       //  ViewData["Message"] = $"You ordered a {PizzaType} pizza and name is {PizzaName}";  ye humne tab usi kia tha jab humei home screen par he msg dikhana tha but ab humne RedirectToPage use kia hai isliye ye line comment kar di hai.
        // RedirectToPage ke through hum dusre page par ja rahe hain, jahan hum message dikhayenge.
       }
}
