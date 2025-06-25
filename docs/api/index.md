# MergeIntervalsPP API Reference

This section contains the complete API reference for the MergeIntervalsPP library.

## Namespaces

### [MergeIntervalsPP](MergeIntervalsPP.yml)

The main namespace containing all the interval-related classes and functionality.

## Classes

### [Interval](MergeIntervalsPP.Interval.yml)

Represents an interval with start and end points. Provides methods for overlap detection, merging, and comparison.

**Key Features:**
- Interval validation
- Overlap detection
- Interval merging
- Comparison operations

### [IntervalMerger](MergeIntervalsPP.IntervalMerger.yml)

Static class providing algorithms for merging collections of overlapping intervals.

**Key Features:**
- Standard merge algorithm
- Optimized merge algorithm
- Overlap detection for collections
- Total coverage calculation

### [IntervalTreeNode](MergeIntervalsPP.IntervalTreeNode.yml)

Represents a node in an interval tree data structure for efficient interval searching.

**Key Features:**
- Interval tree construction
- Overlap searching
- Tree traversal
- Maximum endpoint maintenance

### [Program](MergeIntervalsPP.Program.yml)

The main entry point demonstrating the library functionality.

## Quick Examples

```csharp
// Basic interval operations
var interval1 = new Interval(1, 5);
var interval2 = new Interval(3, 8);
bool overlaps = interval1.OverlapsWith(interval2);

// Merge intervals
var intervals = new List<Interval> { 
    new Interval(1, 3), 
    new Interval(2, 6) 
};
var merged = IntervalMerger.MergeIntervals(intervals);

// Interval tree
var root = new IntervalTreeNode(new Interval(10, 20));
root.Insert(new Interval(5, 15));
var overlapping = root.SearchOverlapping(new Interval(12, 18));
```

## Performance Notes

- Interval merging: O(n log n) time complexity
- Tree search: O(log n + k) time complexity
- Memory usage: O(n) space complexity

For detailed performance analysis, see the [Interval Algorithms](../articles/interval-algorithms.md) article.