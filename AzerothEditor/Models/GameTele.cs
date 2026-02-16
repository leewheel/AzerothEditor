namespace AzerothEditor.Models;

public class GameTele
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float PositionZ { get; set; }
    public float Orientation { get; set; }
    public int MapId { get; set; }
    public string Comment { get; set; } = string.Empty;
}
