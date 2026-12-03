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

    //ToString Override method
    public override string ToString() {
        return $"Coordinates: X: {x}, Y: {y}";
    }
}

static class Program {
    [STAThread]
    static void Main() {
        
        Pool pool1 = new Pool(new Temperature(25.5, "Celsius"), new Location(10.0, 20.0));
        
        Console.WriteLine(pool1.ToString());
        
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}