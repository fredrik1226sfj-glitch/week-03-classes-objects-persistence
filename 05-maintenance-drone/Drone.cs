public class Drone
{
    public string Name { get; set; }
    public int FlightHours { get; set; }

    public Drone(string name, int flightHours)
    {
        Name = name;
        FlightHours = flightHours;
    }

    public string Describe()
    {
        // TODO
        return $"Drone {Name}";
    }

    public bool NeedsService()
    {
        // TODO
        return FlightHours >= 100;
    }
}
