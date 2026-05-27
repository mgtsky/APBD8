namespace APBD8.Application.DTOs;

public class PcComponentDetailsDto
{
    public int Amount { get; set; }
    public ComponentDto Component { get; set; } = null!;
}