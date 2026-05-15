namespace CarBuilderAPI.Models.DTOs;

public class OrderDTO
{
    public int Id { get; set; }

    public DateTime Timestamp { get; set; }

    public int? WheelId { get; set; }

    public int? TechnologyId { get; set; }

    public int? PaintId { get; set; }

    public int? InteriorId { get; set; }

    public bool Fulfilled { get; set; }

    public PaintColorDTO PaintColor { get; set; }

    public InteriorDTO Interior { get; set; }

    public TechnologyDTO Technology { get; set; }

    public WheelsDTO Wheels { get; set; }

    public decimal TotalCost => 
        (PaintColor?.Price ?? 0) + 
        (Interior?.Price ?? 0) + 
        (Technology?.Price ?? 0) + 
        (Wheels?.Price ?? 0);
    
};