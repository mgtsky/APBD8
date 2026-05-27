namespace APBD8.Application.DTOs;

public class PcDetailsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public List<PcComponentDetailsDto> Components { get; set; } = new();
}