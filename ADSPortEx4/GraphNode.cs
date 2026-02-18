using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx4
{
    //Graph node implementation for Assessed Exercise 2

    //Hints : 
    //Use lecture materials from Week 9A and lab sheet 'Lab 9: Graphs Implementation' to aid with base implementation...
    //Then see materials for week 10 when moving onto 4B


    class GraphNode<T>
    {
        // Private fields to store the node ID and adjacency list.
        private T id;
        private LinkedList<T> adjList;
        // Private field to store edge weights corresponding to adjacency list entries.
        private LinkedList<int> edgeWeights;

        // This constructor creates a new graph node with the given ID.
        // It initialises the adjacency list so edges can be added later.
        public GraphNode(T id)
        {
            this.id = id;
            this.adjList = new LinkedList<T>();
            this.edgeWeights = new LinkedList<int>();
        }

        //Functions for EX.4A

        // This property allows reading and writing the node ID.
        // It provides controlled access to the private id field.
        public T ID
        {
            get { return id; }
            set { id = value; }
        }

        // This method adds an edge from this node to another node.
        // It stores the destination node ID in the adjacency list.
        public void AddEdge(GraphNode<T> to)
        {
            if (!adjList.Contains(to.ID))
            {
                adjList.AddLast(to.ID);
            }
        }

        // This method returns the adjacency list containing all connected node IDs.
        // It provides access to see which nodes this node is connected to.
        public LinkedList<T> GetAdjList()
        {
            return adjList;
        }

        // This method returns the list of edge weights corresponding to the adjacency list.
        // It provides access to the travel time weights for weighted edges.
        public LinkedList<int> GetEdgeWeights()
        {
            return edgeWeights;
        }

        //Functions for EX.4B

        // This method adds a weighted edge from this node to another node.
        // It stores both the destination ID and the travel time weight.
        public void AddEdgeWithWeight(GraphNode<T> to, int weight)
        {
            if (!adjList.Contains(to.ID))
            {
                adjList.AddLast(to.ID);
                edgeWeights.AddLast(weight);
            }
        }



    }// End of class
}
