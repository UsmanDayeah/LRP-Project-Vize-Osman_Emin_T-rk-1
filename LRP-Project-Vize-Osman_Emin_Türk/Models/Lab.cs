namespace LRP_Project.Models;

public class Lab
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public List<Computer> Computers { get; set; } = new();
}