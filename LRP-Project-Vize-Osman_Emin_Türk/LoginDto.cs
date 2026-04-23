public class LoginDto
{
    public string StudentNumber { get; set; } = "";
    public string Password { get; set; } = "";
}
public class AssignDto
{
    public int ComputerId { get; set; }
    public string StudentNumber { get; set; } = "";
    public string FullName { get; set; } = "";
}