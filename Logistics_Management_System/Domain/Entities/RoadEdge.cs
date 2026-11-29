namespace Logistics_Management_System.Domain.Entities;
public sealed class RoadEdge
{
    public int Destination { get; }
    public double Weight { get; }
    public RoadEdge? Next { get; set; }
    public RoadEdge(int destination, double weight)
    {
        Destination = destination;
        Weight = weight;
        Next = null;
    }
}
