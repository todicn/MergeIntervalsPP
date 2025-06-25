using System;
using System.Collections.Generic;

namespace MergeIntervalsPP
{
    /// <summary>
    /// The main entry point for the MergeIntervalsPP application.
    /// </summary>
    /// <remarks>
    /// This program demonstrates the functionality of merging overlapping intervals
    /// using various algorithms and data structures.
    /// </remarks>
    public class Program
    {
        /// <summary>
        /// The main method that serves as the entry point for the application.
        /// </summary>
        /// <param name="args">Command line arguments passed to the application.</param>
        /// <remarks>
        /// This method demonstrates various interval operations including:
        /// - Creating intervals
        /// - Merging overlapping intervals
        /// - Using interval trees for efficient searching
        /// </remarks>
        public static void Main(string[] args)
        {
            Console.WriteLine("=== MergeIntervalsPP Demonstration ===\n");

            // Demonstrate basic interval operations
            DemonstrateBasicIntervalOperations();

            // Demonstrate interval merging
            DemonstrateIntervalMerging();

            // Demonstrate interval tree operations
            DemonstrateIntervalTree();

            Console.WriteLine("\n=== Demonstration Complete ===");
        }

        /// <summary>
        /// Demonstrates basic interval operations and functionality.
        /// </summary>
        /// <remarks>
        /// Shows creation, comparison, and basic operations on intervals.
        /// </remarks>
        private static void DemonstrateBasicIntervalOperations()
        {
            Console.WriteLine("1. Basic Interval Operations:");
            Console.WriteLine("-----------------------------");

            var interval1 = new Interval(1, 5);
            var interval2 = new Interval(3, 8);
            var interval3 = new Interval(10, 15);

            Console.WriteLine($"Interval 1: {interval1}");
            Console.WriteLine($"Interval 2: {interval2}");
            Console.WriteLine($"Interval 3: {interval3}");

            Console.WriteLine($"Interval 1 overlaps with Interval 2: {interval1.OverlapsWith(interval2)}");
            Console.WriteLine($"Interval 2 overlaps with Interval 3: {interval2.OverlapsWith(interval3)}");

            if (interval1.OverlapsWith(interval2))
            {
                var merged = interval1.MergeWith(interval2);
                Console.WriteLine($"Merged Interval 1 and 2: {merged}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates the interval merging algorithms.
        /// </summary>
        /// <remarks>
        /// Shows how to merge overlapping intervals from a collection.
        /// </remarks>
        private static void DemonstrateIntervalMerging()
        {
            Console.WriteLine("2. Interval Merging:");
            Console.WriteLine("--------------------");

            var intervals = new List<Interval>
            {
                new Interval(1, 3),
                new Interval(2, 6),
                new Interval(8, 10),
                new Interval(15, 18),
                new Interval(9, 12),
                new Interval(16, 20)
            };

            Console.WriteLine("Original intervals:");
            foreach (var interval in intervals)
            {
                Console.WriteLine($"  {interval}");
            }

            var merged = IntervalMerger.MergeIntervals(intervals);
            Console.WriteLine("\nMerged intervals:");
            foreach (var interval in merged)
            {
                Console.WriteLine($"  {interval}");
            }

            // Demonstrate optimized merging
            var mergedOptimized = IntervalMerger.MergeIntervalsOptimized(intervals);
            Console.WriteLine("\nOptimized merge result:");
            foreach (var interval in mergedOptimized)
            {
                Console.WriteLine($"  {interval}");
            }

            Console.WriteLine($"\nHas overlapping intervals: {IntervalMerger.HasOverlappingIntervals(intervals)}");
            Console.WriteLine($"Total coverage: {IntervalMerger.GetTotalCoverage(intervals)}");

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates interval tree operations and searching.
        /// </summary>
        /// <remarks>
        /// Shows how to build an interval tree and search for overlapping intervals.
        /// </remarks>
        private static void DemonstrateIntervalTree()
        {
            Console.WriteLine("3. Interval Tree Operations:");
            Console.WriteLine("----------------------------");

            // Create interval tree
            var root = new IntervalTreeNode(new Interval(15, 20));
            root.Insert(new Interval(10, 30));
            root.Insert(new Interval(17, 19));
            root.Insert(new Interval(5, 20));
            root.Insert(new Interval(12, 15));
            root.Insert(new Interval(30, 40));

            Console.WriteLine("Interval tree built with intervals:");
            var allIntervals = root.InOrderTraversal();
            foreach (var interval in allIntervals)
            {
                Console.WriteLine($"  {interval}");
            }

            // Search for overlapping intervals
            var searchInterval = new Interval(14, 16);
            Console.WriteLine($"\nSearching for intervals overlapping with {searchInterval}:");
            
            var overlapping = root.SearchOverlapping(searchInterval);
            if (overlapping.Count > 0)
            {
                foreach (var interval in overlapping)
                {
                    Console.WriteLine($"  Found: {interval}");
                }
            }
            else
            {
                Console.WriteLine("  No overlapping intervals found.");
            }

            Console.WriteLine($"\nTree height: {root.GetHeight()}");
            Console.WriteLine($"Root node: {root}");
        }
    }
}
