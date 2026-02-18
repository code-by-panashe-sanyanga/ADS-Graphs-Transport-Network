# ADS Assessed Exercise 4 — Graphs (Transport Network)

**Module:** Algorithms and Data Structures (ADS)
**Author:** [Panashe Sanyanga](https://github.com/code-by-panashe-sanyanga)
**Language:** C# (.NET Framework)

> **Note:** This is a **re-upload** of my university assessed coursework so it lives on my personal GitHub profile alongside my other work.

---

## Data structure & algorithms covered

This exercise is about **Graphs**, implemented generically (`<T> where T : IComparable`) using an **adjacency list** (a `LinkedList` of nodes, each holding its own list of neighbours and edge weights).

It covers:

- Building a graph (nodes and edges)
- **Weighted edges** and graph metrics
- **Breadth-First Search (BFS)** traversal
- **Depth-First Search (DFS)** traversal
- A **greedy "fastest route"** traversal that always follows the lowest-weight edge

## What the program does

It models a **metro / transport network**. Each node is a station (name + passenger capacity) and each edge is a connection between stations with a travel-time weight.

## The three parts

### 4A — Graph basics (`Graph.cs`)
- `AddNode`, `AddEdge` — build the graph
- `NumNodes`, `NumEdges` — size metrics

### 4B — Weighted graph metrics
- `AddWeightedEdge` — connection with a travel-time weight
- `AverageOutbound` — average outbound edges per node
- `AverageTravelTime` — average weight across all weighted edges
- `GetAllConnections` — neighbours of a given station

### 4C — Traversals
- `BFS` — level-by-level using a `Queue`
- `DFS` — go deep first using recursion
- `FastestRoute` — greedy traversal that repeatedly picks the lowest-weight unvisited neighbour

## Traversal comparison

| Traversal | Strategy | Helper structure |
|-----------|----------|------------------|
| BFS | Explore neighbours level by level | Queue |
| DFS | Explore as deep as possible, then backtrack | Recursion (call stack) |
| FastestRoute | Greedy — always take the cheapest edge next | Linear scan of edges |

## Project structure

```
ADSPortEx4/
├── Graph.cs         # Generic graph: nodes, edges, metrics, BFS/DFS/fastest route
├── GraphNode.cs     # A node + its adjacency list and edge weights
├── Station.cs       # Data model: name, passenger capacity (IComparable)
├── Program.cs       # Console harness
├── App.config
├── packages.config
└── Properties/AssemblyInfo.cs
ADSPortEx4.sln
```

## File breakdown

- **`Graph.cs`** — the graph itself: stores nodes in a `LinkedList`, adds nodes/edges (weighted and unweighted), computes metrics, and runs the BFS, DFS, and greedy fastest-route traversals.
- **`GraphNode.cs`** — a single graph node holding its ID and its adjacency list (neighbours) plus the matching edge weights.
- **`Station.cs`** — the value stored at a node; compares by name so stations can be looked up and ordered.
- **`Program.cs`** — builds a sample network and demonstrates the metrics and traversals.

## How to run it

**Visual Studio**

1. Open `ADSPortEx4.sln`.
2. Press **F5** or **Ctrl+F5**.

**Command line**

```bash
msbuild ADSPortEx4.sln
ADSPortEx4\bin\Debug\ADSPortEx4.exe
```

## Key takeaways

- How an adjacency list represents a graph and why it suits sparse graphs.
- The difference between BFS (queue) and DFS (recursion/stack) and the order they visit nodes.
- Why a greedy "always cheapest next edge" route is fast but not guaranteed to be the true shortest path (that would need Dijkstra's algorithm).
