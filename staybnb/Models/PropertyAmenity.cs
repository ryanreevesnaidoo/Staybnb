namespace staybnb.Models;
// Ammenity for the host properties
public class PropertyAmenity
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string Name { get; set; } = "";
    public HostProperty? Property { get; set; }
}
