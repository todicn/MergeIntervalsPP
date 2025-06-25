# MergeIntervalsPP Documentation

Welcome to the MergeIntervalsPP project documentation. This library provides comprehensive functionality for working with intervals, including merging overlapping intervals and implementing interval tree data structures.

## Overview

The MergeIntervalsPP library consists of three main components:

- **[Interval](xref:MergeIntervalsPP.Interval)**: A class representing an interval with start and end points
- **[IntervalMerger](xref:MergeIntervalsPP.IntervalMerger)**: Static methods for merging overlapping intervals
- **[IntervalTreeNode](xref:MergeIntervalsPP.IntervalTreeNode)**: A node in an interval tree data structure for efficient interval queries

## Key Features

### Interval Operations
- Create intervals with validation
- Check for overlaps between intervals
- Merge overlapping intervals
- Compare intervals for sorting

### Interval Merging
- Merge collections of overlapping intervals
- Multiple algorithms available (standard and optimized)
- Check for overlapping intervals in collections
- Calculate total coverage of intervals

### Interval Tree
- Build interval trees for efficient searching
- Search for overlapping intervals
- In-order traversal of intervals
- Maintain interval tree invariants

## Quick Start

```csharp
using MergeIntervalsPP;

// Create intervals
var interval1 = new Interval(1, 5);
var interval2 = new Interval(3, 8);

// Check for overlap
bool overlaps = interval1.OverlapsWith(interval2); // true

// Merge intervals
var merged = interval1.MergeWith(interval2); // [1, 8]

// Merge a collection of intervals
var intervals = new List<Interval>
{
    new Interval(1, 3),
    new Interval(2, 6),
    new Interval(8, 10)
};

var mergedIntervals = IntervalMerger.MergeIntervals(intervals);
// Result: [1, 6], [8, 10]
```

## Performance

- **Interval Merging**: O(n log n) time complexity due to sorting
- **Interval Tree Search**: O(log n) average case for balanced trees
- **Memory Usage**: O(n) space complexity for storing intervals

## API Reference

For detailed API documentation, see the [API Reference](api/index.md) section.

## Examples

For more comprehensive examples, check out the demonstration program in `Program.cs` which shows:
- Basic interval operations
- Interval merging algorithms
- Interval tree construction and searching