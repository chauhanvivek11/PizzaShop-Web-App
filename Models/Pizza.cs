namespace MyFirstApp.Models;

public class Pizza
{
    public int Id { get; set; }// Primary Key (Har pizza ki unique ID)
    public string Name { get; set; } = "";
    public string Size { get; set; } = "";
    public float Price { get; set; }
    public bool IsGlutenFree { get; set; }
}