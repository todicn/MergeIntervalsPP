# Interval Tree Visualizer

A interactive Blazor Server application that visualizes how interval trees update as new intervals are added. This application demonstrates the concepts of interval trees, AVL balancing, and efficient interval search operations.

## Features

- **Real-time Tree Visualization**: Watch the interval tree structure update as new intervals are added
- **AVL Self-Balancing**: The tree automatically performs rotations to maintain balance
- **Timeline View**: See all intervals displayed on a visual timeline
- **Interactive Controls**: Add intervals manually or automatically
- **Overlap Search**: Search for intervals that overlap with a given range
- **Operation Logging**: Track all tree operations in real-time

## Project Structure

```
IntervalTreeVisualizer/
├── Models/
│   ├── Interval.cs              # Represents a time interval
│   ├── IntervalTreeNode.cs      # Tree node with interval data
│   └── IntervalTree.cs          # AVL-balanced interval tree implementation
├── Services/
│   └── IntervalTreeService.cs   # Service managing tree state and operations
├── Components/
│   ├── TreeVisualization.razor  # SVG-based tree structure visualization
│   ├── TimelineVisualization.razor # Timeline view of intervals
│   └── Pages/
│       ├── Home.razor           # Landing page with project info
│       └── IntervalTreePage.razor # Main visualizer page
└── Program.cs                   # Application configuration
```

## How to Run

1. Make sure you have .NET 8 SDK installed
2. Navigate to the project directory
3. Run the application:
   ```bash
   dotnet run
   ```
4. Open your browser and navigate to the displayed URL (usually https://localhost:5001)

## How to Use

### Adding Intervals
- **Manual**: Enter start and end values, then click "Add Interval"
- **Auto-Add**: Click "Start Auto-Add" to automatically add predefined intervals
- **Stop Auto-Add**: Click "Stop Auto-Add" to pause automatic addition

### Searching for Overlapping Intervals
1. Click "Search Overlapping" to enable search mode
2. Enter the search range (start and end values)
3. Click "Search Overlapping" again to execute the search
4. Results will be highlighted in the visualizations

### Viewing the Tree
- **Tree Structure**: Shows the actual tree nodes with interval ranges and max-end values
- **Timeline View**: Shows all intervals laid out on a time axis
- **Operation Log**: Displays recent tree operations

## Key Concepts Demonstrated

### Interval Tree Properties
- Each node stores an interval [start, end]
- Each node maintains the maximum end value in its subtree
- Tree is ordered by interval start times
- Self-balancing using AVL rotations

### Search Optimization
- Efficient overlap detection using max-end values
- Pruning of search paths that cannot contain overlapping intervals
- O(log n + k) search complexity where k is the number of results

### AVL Balancing
- Automatic rotations to maintain tree balance
- Height difference between subtrees never exceeds 1
- Ensures logarithmic time complexity for operations

## Technical Details

- **Framework**: ASP.NET Core Blazor Server (.NET 8)
- **Visualization**: SVG-based graphics with real-time updates
- **Architecture**: Service-based with dependency injection
- **UI**: Bootstrap 5 with Font Awesome icons
- **Real-time Updates**: SignalR-powered automatic refresh

## Example Use Cases

Interval trees are useful for:
- **Calendar Applications**: Finding conflicting appointments
- **Resource Scheduling**: Detecting booking conflicts
- **Computational Geometry**: Line segment intersection queries
- **Bioinformatics**: Gene sequence overlap detection
- **Network Monitoring**: Time-based event correlation

## Performance

The implementation provides:
- O(log n) insertion time
- O(log n + k) search time (k = number of results)
- O(n) space complexity
- Automatic balancing ensures optimal performance

---

Built with ❤️ using ASP.NET Core Blazor Server