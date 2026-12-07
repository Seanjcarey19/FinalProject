namespace FinalProject;

static class Program {

    //Nearest-neighbor sort: rearranges the keys so key 0 is the pool closest to the grid origin (0, 0),
    //key 1 is the remaining pool closest to key 0, key 2 is the remaining pool closest to key 1, and so on.
    //The dictionary is modified in place so every reference to it (e.g. Form1) sees the new order.
    public static void DistanceSort(Dictionary<int, Pool> objectInstance) {
        //Creates a new list with all the pools, creates a location instance for the origin, and clears the dictionary to avoid errors
        List<Pool> remaining = new List<Pool>(objectInstance.Values);
        Location current = new Location(0, 0);
        objectInstance.Clear();

        //Iterates through pools until all are removed from the list
        for (int newKey = 0; remaining.Count > 0; newKey++) {
            int closestIndex = 0;
            
            //Assigns the reference point to closestDistance (the original point being the origin), then compares the reference to the remaining in the list to find the next closest pool
            double closestDistance = current.DistanceTo(remaining[0].Location);
            for (int j = 1; j < remaining.Count; j++) {
                double distance = current.DistanceTo(remaining[j].Location);
                if (distance < closestDistance) {
                    closestDistance = distance;
                    closestIndex = j;
                }
            }

            //Assigns the closest pool the next key and removes it from the list
            Pool closest = remaining[closestIndex];
            objectInstance.Add(newKey, closest);
            remaining.RemoveAt(closestIndex);

            //New reference point is assigned for next loop through the list
            current = closest.Location;
        }
    }
    
    [STAThread]
    static void Main() {
        //Dictionary to track object instances. Each pool is stored with an incrementing key.
        Dictionary<int, Pool> objectInstance = new Dictionary<int, Pool>();

        Console.WriteLine($"Pool.Count = {Pool.Count}");
        HashSet<(int, int)> used = new HashSet<(int, int)>();

        //Creates 7 pools (A-G) at distinct random locations
        for (int i = 0; i < 7; i++) {
            (int, int) spot;
            do {
                spot = (Random.Shared.Next(0, 20), Random.Shared.Next(0, 20));
            } while (!used.Add(spot));
            objectInstance.Add(i, new Pool(((char)('A' + i)).ToString(), new Temperature(98, "F"), new Location(spot.Item1, spot.Item2)));
        }

        DistanceSort(objectInstance);

        string route = "(0,0)";
        foreach (Pool pool in objectInstance.Values) {
            pool.Temperature.Degree = Random.Shared.Next(98, 105);
            route += $" >> {pool.Name} with temperature at {pool.Temperature.Degree} degree {pool.Temperature.Scale}";
        }
        Console.WriteLine(route);

        ApplicationConfiguration.Initialize();
        //Passes reference to Form1 for visualisation on form
        Application.Run(new Form1(objectInstance));
    }
}