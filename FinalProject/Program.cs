namespace FinalProject;

static class Program {
    
    
    [STAThread]
    static void Main() {
        //Dictionary to track object instances. Each pool will have a unique key derived from the instance value.
        Dictionary<Pool, String> objectInstance = new Dictionary<Pool, String>();

        for (int i = 0; i < 7; i++) {
            Pool pool = new Pool(new Temperature(Random.Shared.Next(10,30), "Celsius"), new Location(Random.Shared.Next(0,20), Random.Shared.Next(0,20)));
            objectInstance.Add(pool, $"{i}");
        }
        
        //Prints each pool using its overridden ToString (which also calls Temperature's and Location's ToString)
        foreach (KeyValuePair<Pool, String> entry in objectInstance) {
            Console.WriteLine($"Pool {entry.Value}: {entry.Key}");
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}