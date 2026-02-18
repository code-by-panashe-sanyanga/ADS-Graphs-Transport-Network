using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx4
{
    internal class Program
    {
        // Graph instance to store the metro network.
        static Graph<Station> metroGraph = new Graph<Station>();
        // List to store all added stations so they can be found by name.
        static List<Station> allStations = new List<Station>();

        // This method displays the menu and handles user interaction with the graph.
        // It provides options to add nodes, edges, view metrics, and run traversals.
        static void Main(string[] args)
        {
            //Create a Menu driven interface here so a user can interact with your implementations

            //I.e. while(true){
            // print to user - "Select an option"
            // "1. Add Loot Node"
            // "2. Add new edge... ect
            //}

            while (true)
            {
                Console.WriteLine("Metro Network Graph Menu");
                Console.WriteLine("1. Add Station");
                Console.WriteLine("2. Add Connection");
                Console.WriteLine("3. Add Weighted Connection");
                Console.WriteLine("4. View Node Count");
                Console.WriteLine("5. View Edge Count");
                Console.WriteLine("6. View Average Outbound");
                Console.WriteLine("7. View Average Travel Time");
                Console.WriteLine("8. View Connections for Station");
                Console.WriteLine("9. Run BFS Traversal");
                Console.WriteLine("10. Run DFS Traversal");
                Console.WriteLine("11. Run Fastest Route");
                Console.WriteLine("12. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddStation();
                        break;

                    case "2":
                        AddConnection();
                        break;

                    case "3":
                        AddWeightedConnection();
                        break;

                    case "4":
                        ViewNodeCount();
                        break;

                    case "5":
                        ViewEdgeCount();
                        break;

                    case "6":
                        ViewAverageOutbound();
                        break;

                    case "7":
                        ViewAverageTravelTime();
                        break;

                    case "8":
                        ViewConnections();
                        break;

                    case "9":
                        RunBFS();
                        break;

                    case "10":
                        RunDFS();
                        break;

                    case "11":
                        RunFastestRoute();
                        break;

                    case "12":
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Please enter a number between 1 and 12.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        // This method allows the user to add a new station to the graph.
        // It reads the station name and passenger capacity, then creates and adds the station.
        static void AddStation()
        {
            Console.Write("Enter station name: ");
            string name = Console.ReadLine();

            Console.Write("Enter passenger capacity: ");
            if (int.TryParse(Console.ReadLine(), out int capacity))
            {
                Station station = new Station(name, capacity);
                metroGraph.AddNode(station);
                allStations.Add(station);
                Console.WriteLine($"Station {name} added successfully.");
            }
            else
            {
                Console.WriteLine("Invalid capacity. Please enter a number.");
            }
        }

        // This method allows the user to add a connection between two stations.
        // It reads station names and creates an edge between them.
        static void AddConnection()
        {
            Console.Write("Enter source station name: ");
            string fromName = Console.ReadLine();

            Console.Write("Enter destination station name: ");
            string toName = Console.ReadLine();

            Station fromStation = FindStationByName(fromName);
            Station toStation = FindStationByName(toName);

            if (fromStation != null && toStation != null)
            {
                metroGraph.AddEdge(fromStation, toStation);
                Console.WriteLine($"Connection from {fromName} to {toName} added successfully.");
            }
            else
            {
                Console.WriteLine("One or both stations not found.");
            }
        }

        // This method allows the user to add a weighted connection between two stations.
        // It reads station names and travel time, then creates a weighted edge.
        static void AddWeightedConnection()
        {
            Console.Write("Enter source station name: ");
            string fromName = Console.ReadLine();

            Console.Write("Enter destination station name: ");
            string toName = Console.ReadLine();

            Console.Write("Enter travel time in minutes: ");
            if (int.TryParse(Console.ReadLine(), out int weight))
            {
                Station fromStation = FindStationByName(fromName);
                Station toStation = FindStationByName(toName);

                if (fromStation != null && toStation != null)
                {
                    metroGraph.AddWeightedEdge(fromStation, toStation, weight);
                    Console.WriteLine($"Weighted connection from {fromName} to {toName} with {weight} minutes added successfully.");
                }
                else
                {
                    Console.WriteLine("One or both stations not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid travel time. Please enter a number.");
            }
        }

        // This method displays the total number of nodes in the graph.
        static void ViewNodeCount()
        {
            int count = metroGraph.NumNodes();
            Console.WriteLine($"Total stations: {count}");
        }

        // This method displays the total number of edges in the graph.
        static void ViewEdgeCount()
        {
            int count = metroGraph.NumEdges();
            Console.WriteLine($"Total connections: {count}");
        }

        // This method displays the average number of outbound edges per node.
        static void ViewAverageOutbound()
        {
            double average = metroGraph.AverageOutbound();
            Console.WriteLine($"Average outbound connections: {average:F2}");
        }

        // This method displays the average travel time across all weighted edges.
        static void ViewAverageTravelTime()
        {
            double average = metroGraph.AverageTravelTime();
            Console.WriteLine($"Average travel time: {average:F2} minutes");
        }

        // This method displays all stations connected to a given station.
        static void ViewConnections()
        {
            Console.Write("Enter station name: ");
            string name = Console.ReadLine();

            Station station = FindStationByName(name);
            if (station != null)
            {
                List<Station> connections = metroGraph.GetAllConnections(station);
                Console.WriteLine($"Connections from {name}:");
                foreach (Station conn in connections)
                {
                    Console.WriteLine($"  - {conn.Name}");
                }
            }
            else
            {
                Console.WriteLine("Station not found.");
            }
        }

        // This method runs a BFS traversal starting from a given station.
        static void RunBFS()
        {
            Console.Write("Enter starting station name: ");
            string name = Console.ReadLine();

            Station startStation = FindStationByName(name);
            if (startStation != null)
            {
                List<Station> visited = new List<Station>();
                metroGraph.BFS(startStation, ref visited);
                Console.WriteLine("BFS Traversal:");
                foreach (Station station in visited)
                {
                    Console.WriteLine($"  - {station.Name}");
                }
            }
            else
            {
                Console.WriteLine("Station not found.");
            }
        }

        // This method runs a DFS traversal starting from a given station.
        static void RunDFS()
        {
            Console.Write("Enter starting station name: ");
            string name = Console.ReadLine();

            Station startStation = FindStationByName(name);
            if (startStation != null)
            {
                List<Station> visited = new List<Station>();
                metroGraph.DFS(startStation, ref visited);
                Console.WriteLine("DFS Traversal:");
                foreach (Station station in visited)
                {
                    Console.WriteLine($"  - {station.Name}");
                }
            }
            else
            {
                Console.WriteLine("Station not found.");
            }
        }

        // This method runs the fastest route algorithm starting from a given station.
        static void RunFastestRoute()
        {
            Console.Write("Enter starting station name: ");
            string name = Console.ReadLine();

            Station startStation = FindStationByName(name);
            if (startStation != null)
            {
                List<Station> route = new List<Station>();
                metroGraph.FastestRoute(startStation, ref route);
                Console.WriteLine("Fastest Route:");
                foreach (Station station in route)
                {
                    Console.WriteLine($"  - {station.Name}");
                }
            }
            else
            {
                Console.WriteLine("Station not found.");
            }
        }

        // Helper method to find a station by name from the list of added stations.
        // Returns null if the station is not found.
        static Station FindStationByName(string name)
        {
            foreach (Station station in allStations)
            {
                if (station.Name == name)
                {
                    return station;
                }
            }
            return null;
        }
    }
}
