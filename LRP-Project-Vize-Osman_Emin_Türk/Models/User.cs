namespace LRP_Project.Models;

public class User
{
    public int Id { get; set; }
    public string StudentNumber { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "Student"; // Admin / Student

    public int? ComputerId { get; set; }
    public Computer? Computer { get; set; }
}