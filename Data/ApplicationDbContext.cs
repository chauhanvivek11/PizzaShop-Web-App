using Microsoft.EntityFrameworkCore;
using MyFirstApp.Models;

namespace MyFirstApp.Data;

// Ye class DbContext se inherit karti hai (matlab iske paas database powers hain)
public class ApplicationDbContext : DbContext
{
    // Constructor: Ye configuration settings leta hai
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
    {
    }


    // Ye property batati hai ki database mein 'Pizzas' naam ki table banani hai
    public DbSet<Pizza> Pizzas { get; set; } // Ye table jisme pizzas store honge
}