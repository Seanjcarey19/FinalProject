namespace FinalProject;

public class Pool {
    private Temperature temperature;
    private Location location;
    
    //Static int tracking instancing. Constructor increments instance for every object created.
    public static int instance = 0;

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
    private double x;
    private double y;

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
