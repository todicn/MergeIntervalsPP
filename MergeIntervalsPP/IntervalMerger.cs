using System;
using System.Collections.Generic;
using System.Linq;

namespace MergeIntervalsPP
{
    /// <summary>
    /// Provides functionality to merge overlapping intervals.
    /// </summary>
    /// <remarks>
    /// This class contains algorithms to efficiently merge overlapping intervals
    /// and can be used for scheduling, time management, or range consolidation tasks.
    /// </remarks>
    public class IntervalMerger
    {
        /// <summary>
        /// Merges overlapping intervals from a collection of intervals.
        /// </summary>
        /// <param name="intervals">The collection of intervals to merge.</param>
        /// <returns>A new list containing the merged intervals.</returns>
        /// <exception cref="ArgumentNullException">Thrown when intervals is null.</exception>
        /// <remarks>
        /// The algorithm sorts intervals by start time and then merges overlapping ones.
        /// Time complexity: O(n log n) where n is the number of intervals.
        /// Space complexity: O(n) for the result list.
        /// </remarks>
        /// <example>
        /// <code>
        /// var intervals = new List&lt;Interval&gt;
        /// {
        ///     new Interval(1, 3),
        ///     new Interval(2, 6),
        ///     new Interval(8, 10)
        /// };
        /// var merged = IntervalMerger.MergeIntervals(intervals);
        /// // Result: [1, 6], [8, 10]
        /// </code>
        /// </example>
        public static List<Interval> MergeIntervals(IEnumerable<Interval> intervals)
        {
            if (intervals == null)
            {
                throw new ArgumentNullException(nameof(intervals));
            }

            var sortedIntervals = intervals
                .Where(i => i != null)
                .OrderBy(i => i.Start)
                .ToList();

            if (sortedIntervals.Count == 0)
            {
                return new List<Interval>();
            }

            var merged = new List<Interval> { sortedIntervals[0] };

            for (int i = 1; i < sortedIntervals.Count; i++)
            {
                var current = sortedIntervals[i];
                var lastMerged = merged[merged.Count - 1];

                if (current.OverlapsWith(lastMerged))
                {
                    // Merge the intervals
                    merged[merged.Count - 1] = lastMerged.MergeWith(current);
                }
                else
                {
                    // No overlap, add as new interval
                    merged.Add(current);
                }
            }

            return merged;
        }

        /// <summary>
        /// Merges overlapping intervals using an optimized approach with early termination.
        /// </summary>
        /// <param name="intervals">The collection of intervals to merge.</param>
        /// <returns>A new list containing the merged intervals.</returns>
        /// <exception cref="ArgumentNullException">Thrown when intervals is null.</exception>
        /// <remarks>
        /// This method provides an alternative implementation that may perform better
        /// on certain datasets by using early termination strategies.
        /// </remarks>
        public static List<Interval> MergeIntervalsOptimized(IEnumerable<Interval> intervals)
        {
            if (intervals == null)
            {
                throw new ArgumentNullException(nameof(intervals));
            }

            var intervalList = intervals.Where(i => i != null).ToList();
            
            if (intervalList.Count <= 1)
            {
                return new List<Interval>(intervalList);
            }

            // Sort by start time, then by end time for stability
            intervalList.Sort();

            var result = new List<Interval>();
            var currentMerged = intervalList[0];

            for (int i = 1; i < intervalList.Count; i++)
            {
                var next = intervalList[i];

                if (currentMerged.End >= next.Start)
                {
                    // Overlapping intervals - merge them
                    currentMerged = new Interval(
                        currentMerged.Start, 
                        Math.Max(currentMerged.End, next.End));
                }
                else
                {
                    // Non-overlapping - add current merged interval to result
                    result.Add(currentMerged);
                    currentMerged = next;
                }
            }

            // Add the last merged interval
            result.Add(currentMerged);
            return result;
        }

        /// <summary>
        /// Checks if any intervals in the collection overlap.
        /// </summary>
        /// <param name="intervals">The collection of intervals to check.</param>
        /// <returns>True if any intervals overlap; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when intervals is null.</exception>
        public static bool HasOverlappingIntervals(IEnumerable<Interval> intervals)
        {
            if (intervals == null)
            {
                throw new ArgumentNullException(nameof(intervals));
            }

            var sortedIntervals = intervals
                .Where(i => i != null)
                .OrderBy(i => i.Start)
                .ToList();

            for (int i = 0; i < sortedIntervals.Count - 1; i++)
            {
                if (sortedIntervals[i].OverlapsWith(sortedIntervals[i + 1]))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets the total coverage span of all intervals after merging.
        /// </summary>
        /// <param name="intervals">The collection of intervals.</param>
        /// <returns>The total span covered by all intervals.</returns>
        /// <exception cref="ArgumentNullException">Thrown when intervals is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when intervals collection is empty.</exception>
        public static int GetTotalCoverage(IEnumerable<Interval> intervals)
        {
            if (intervals == null)
            {
                throw new ArgumentNullException(nameof(intervals));
            }

            var mergedIntervals = MergeIntervals(intervals);
            
            if (mergedIntervals.Count == 0)
            {
                throw new InvalidOperationException("Cannot calculate coverage for empty interval collection");
            }

            return mergedIntervals.Sum(interval => interval.End - interval.Start + 1);
        }
    }
}