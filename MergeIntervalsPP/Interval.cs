using System;

namespace MergeIntervalsPP
{
    /// <summary>
    /// Represents an interval with start and end points.
    /// </summary>
    /// <remarks>
    /// This class is used to represent time intervals, ranges, or any other type of interval
    /// that has a defined start and end point.
    /// </remarks>
    public class Interval : IComparable<Interval>
    {
        /// <summary>
        /// Gets or sets the start point of the interval.
        /// </summary>
        /// <value>The start value of the interval.</value>
        public int Start { get; set; }

        /// <summary>
        /// Gets or sets the end point of the interval.
        /// </summary>
        /// <value>The end value of the interval.</value>
        public int End { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Interval"/> class.
        /// </summary>
        /// <param name="start">The start point of the interval.</param>
        /// <param name="end">The end point of the interval.</param>
        /// <exception cref="ArgumentException">Thrown when start is greater than end.</exception>
        public Interval(int start, int end)
        {
            if (start > end)
            {
                throw new ArgumentException("Start cannot be greater than end", nameof(start));
            }
            
            Start = start;
            End = end;
        }

        /// <summary>
        /// Determines whether this interval overlaps with another interval.
        /// </summary>
        /// <param name="other">The other interval to check for overlap.</param>
        /// <returns>True if the intervals overlap; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when other is null.</exception>
        public bool OverlapsWith(Interval other)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }

            return Start <= other.End && End >= other.Start;
        }

        /// <summary>
        /// Merges this interval with another interval.
        /// </summary>
        /// <param name="other">The interval to merge with.</param>
        /// <returns>A new merged interval.</returns>
        /// <exception cref="ArgumentNullException">Thrown when other is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when intervals don't overlap.</exception>
        public Interval MergeWith(Interval other)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }

            if (!OverlapsWith(other))
            {
                throw new InvalidOperationException("Cannot merge non-overlapping intervals");
            }

            return new Interval(Math.Min(Start, other.Start), Math.Max(End, other.End));
        }

        /// <summary>
        /// Compares this interval with another interval for ordering purposes.
        /// </summary>
        /// <param name="other">The interval to compare with.</param>
        /// <returns>
        /// A value that indicates the relative order of the objects being compared.
        /// </returns>
        public int CompareTo(Interval? other)
        {
            if (other == null) return 1;
            
            int startComparison = Start.CompareTo(other.Start);
            return startComparison != 0 ? startComparison : End.CompareTo(other.End);
        }

        /// <summary>
        /// Returns a string representation of the interval.
        /// </summary>
        /// <returns>A string in the format [start, end].</returns>
        public override string ToString()
        {
            return $"[{Start}, {End}]";
        }

        /// <summary>
        /// Determines whether the specified object is equal to the current interval.
        /// </summary>
        /// <param name="obj">The object to compare with the current interval.</param>
        /// <returns>True if the specified object is equal to the current interval; otherwise, false.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is Interval other)
            {
                return Start == other.Start && End == other.End;
            }
            return false;
        }

        /// <summary>
        /// Returns the hash code for this interval.
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Start, End);
        }
    }
}