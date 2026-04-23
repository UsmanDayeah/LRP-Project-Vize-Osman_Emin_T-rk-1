namespace LRP_Project.Models;

public class Computer
{
    public int Id { get; set; }
    public string AssetCode { get; set; } = ""; // LAB1-PC-01
    public string Brand { get; set; } = "";
    public string CPU { get; set; } = "";
    public int RAM { get; set; }

    public bool HDMI { get; set; }
    public bool Veyon { get; set; }

    public int LabId { get; set; }
    public Lab? Lab { get; set; }

    public User? User { get; set; }
}