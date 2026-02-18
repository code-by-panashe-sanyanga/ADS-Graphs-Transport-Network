using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx4
{
    //Graph implementation for Assessed Exercise 4

    //Hints : 
    //Use lecture materials from Week 9A
    // and lab sheet 'Lab 9: Graphs Implementation' to aid with base implementation.

    //For 4B, review material from lecture 9B and lab 10 to aid with the implementation of these metrics

    //For 4C, see lecture 10A and lab 10 to aid with your traversal implementation

    class Graph<T> where T : IComparable
    {
        // Private field to store all nodes in the graph.
        private LinkedList<GraphNode<T>> nodes;

        // This constructor creates an empty graph with no nodes.
        // It initialises the list so nodes can be added later.
        public Graph()
        {
            nodes = new LinkedList<GraphNode<T>>();
        }

        //Functions for EX.4A

        // This method adds a new node to the graph with the given ID.
        // It creates a new GraphNode and adds it to the nodes list if it does not already exist.
        public void AddNode(T id)
        {
            if (GetNode(id) == null)
            {
                GraphNode<T> newNode = new GraphNode<T>(id);
                nodes.AddLast(newNode);
            }
        }

        // Helper method to find a node by its ID.
        // Returns null if the node is not found.
        private GraphNode<T> GetNode(T id)
        {
            foreach (GraphNode<T> node in nodes)
            {
                if (node.ID.CompareTo(id) == 0)
                {
                    return node;
                }
            }
            return null;
        }

        // This method adds an edge between two nodes in the graph.
        // It finds both nodes and adds a connection from the source to the destination.
        public void AddEdge(T from, T to)
        {
            GraphNode<T> fromNode = GetNode(from);
            GraphNode<T> toNode = GetNode(to);

            if (fromNode != null && toNode != null)
            {
                fromNode.AddEdge(toNode);
            }
        }

        // This method returns the total number of nodes in the graph.
        // It counts all nodes currently stored in the nodes list.
        public int NumNodes()
        {
            return nodes.Count;
        }

        // This method returns the total number of edges in the graph.
        // It counts all edges by summing the adjacency list sizes for each node.
        public int NumEdges()
        {
            int totalEdges = 0;
            foreach (GraphNode<T> node in nodes)
            {
                totalEdges += node.GetAdjList().Count;
            }
            return totalEdges;
        }

        //Functions for EX.4B

        // This method adds a weighted edge between two nodes in the graph.
        // It finds both nodes and adds a connection with a travel time weight.
        public void AddWeightedEdge(T from, T to, int weight)
        {
            GraphNode<T> fromNode = GetNode(from);
            GraphNode<T> toNode = GetNode(to);

            if (fromNode != null && toNode != null)
            {
                fromNode.AddEdgeWithWeight(toNode, weight);
            }
        }

        // This method calculates the average number of outbound edges per node.
        // It sums the adjacency list sizes and divides by the number of nodes.
        public double AverageOutbound()
        {
            if (nodes.Count == 0)
                return 0;

            int totalOutbound = 0;
            foreach (GraphNode<T> node in nodes)
            {
                totalOutbound += node.GetAdjList().Count;
            }
            return (double)totalOutbound / nodes.Count;
        }

        // This method calculates the average travel time weight across all weighted edges.
        // It sums all edge weights and divides by the total number of weighted edges.
        public double AverageTravelTime()
        {
            int totalWeight = 0;
            int edgeCount = 0;

            foreach (GraphNode<T> node in nodes)
            {
                LinkedList<int> weights = node.GetEdgeWeights();
                foreach (int weight in weights)
                {
                    totalWeight += weight;
                    edgeCount++;
                }
            }

            if (edgeCount == 0)
                return 0;

            return (double)totalWeight / edgeCount;
        }

        // This method returns a list of all node IDs connected to the given node.
        // It finds the node and returns a copy of its adjacency list as a List.
        public List<T> GetAllConnections(T id)
        {
            GraphNode<T> node = GetNode(id);
            if (node == null)
                return new List<T>();

            List<T> connections = new List<T>();
            foreach (T adjID in node.GetAdjList())
            {
                connections.Add(adjID);
            }
            return connections;
        }

        //Functions for EX.4C

        // This method performs a breadth-first search traversal starting from the given node.
        // It visits nodes level by level and adds them to the visited list in order.
        public void BFS(T startID, ref List<T> visited)
        {
            if (GetNode(startID) == null)
                return;

            visited.Clear();
            Queue<T> queue = new Queue<T>();
            queue.Enqueue(startID);
            visited.Add(startID);

            while (queue.Count > 0)
            {
                T currentID = queue.Dequeue();
                GraphNode<T> currentNode = GetNode(currentID);

                foreach (T neighborID in currentNode.GetAdjList())
                {
                    if (!visited.Contains(neighborID))
                    {
                        visited.Add(neighborID);
                        queue.Enqueue(neighborID);
                    }
                }
            }
        }

        // This method performs a depth-first search traversal starting from the given node.
        // It visits nodes by going as deep as possible before backtracking.
        public void DFS(T startID, ref List<T> visited)
        {
            if (GetNode(startID) == null)
                return;

            visited.Clear();
            DFSRecursive(startID, visited);
        }

        // Helper method for recursive depth-first search.
        // It visits the current node and recursively visits all unvisited neighbors.
        private void DFSRecursive(T nodeID, List<T> visited)
        {
            visited.Add(nodeID);
            GraphNode<T> currentNode = GetNode(nodeID);

            foreach (T neighborID in currentNode.GetAdjList())
            {
                if (!visited.Contains(neighborID))
                {
                    DFSRecursive(neighborID, visited);
                }
            }
        }

        // This method finds the fastest route by always choosing the edge with lowest travel time.
        // It traverses from the start node, never revisiting stations, until no more connections are available.
        public void FastestRoute(T startID, ref List<T> visited)
        {
            if (GetNode(startID) == null)
                return;

            visited.Clear();
            T currentID = startID;
            visited.Add(currentID);

            while (true)
            {
                GraphNode<T> currentNode = GetNode(currentID);
                LinkedList<T> adjList = currentNode.GetAdjList();
                LinkedList<int> weights = currentNode.GetEdgeWeights();

                T bestNeighbor = default(T);
                int bestWeight = int.MaxValue;
                bool found = false;

                LinkedListNode<T> adjNode = adjList.First;
                LinkedListNode<int> weightNode = weights.First;

                while (adjNode != null && weightNode != null)
                {
                    if (!visited.Contains(adjNode.Value) && weightNode.Value < bestWeight)
                    {
                        bestNeighbor = adjNode.Value;
                        bestWeight = weightNode.Value;
                        found = true;
                    }
                    adjNode = adjNode.Next;
                    weightNode = weightNode.Next;
                }

                if (!found)
                    break;

                visited.Add(bestNeighbor);
                currentID = bestNeighbor;
            }
        }


        //Free space, use as needed




    }//End of class
}
