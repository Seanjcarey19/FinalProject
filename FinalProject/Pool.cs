namespace FinalProject;

public class Pool {
    private Temperature temperature;
    private Location location;
    
    //Static int tracking instancing. Constructor increments instance for every object created.
    public static int instance = 0;

    //Read-only access to the pool's location (used by Form1 to draw the pool on the grid)
    public Location Location => location;

    //Read-only access to the pool's temperature (used by Form1 to label the pool on the grid)
    public Temperature Temperature => temperature;

    //Constructor
    public Pool(Temperature temperature, Location location) {
        this.temperature = temperature;
        this.location = location;
        instance++;
        Console.WriteLine($"Pool instance {instance} created.");
    }

    //ToString Override method
    public override string ToString() {
        return $"Pool -> {temperature}, {location}";
    }
}

public class Temperature {
    private double degree;
    private string scale;

    //Read-only access to the reading and its units
    public double Degree => degree;
    public string Scale => scale;

    //Constructor
    public Temperature(double degree, string scale) {
        this.degree = degree;
        this.scale = scale;
    }

    //ToString Override method
    public override string ToString() {
        return $"Degree: {degree} {scale}";
    }
}

public class Location {
    public double x;
    public double y;

    //Constructor
    public Location(double x, double y) {
        this.x = x;
        this.y = y;
    }
    
    //Passes an object into method and calculates distance between referenced object and passed object
    public double DistanceTo(Location l)
    {
        double dx = x - l.x;
        double dy = y - l.y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    //ToString Override method
    public override string ToString() {
        return $"Coordinates: X: {x}, Y: {y}";
    }
    
}
