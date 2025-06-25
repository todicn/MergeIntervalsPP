using System;
using System.Collections.Generic;

namespace MergeIntervalsPP
{
    /// <summary>
    /// Represents a node in an interval tree data structure.
    /// </summary>
    /// <remarks>
    /// An interval tree is a specialized binary search tree that allows for efficient
    /// querying of intervals. Each node stores an interval and maintains information
    /// about the maximum endpoint in its subtree.
    /// </remarks>
    public class IntervalTreeNode
    {
        /// <summary>
        /// Gets or sets the interval stored in this node.
        /// </summary>
        /// <value>The interval associated with this node.</value>
        public Interval Interval { get; set; }

        /// <summary>
        /// Gets or sets the maximum endpoint of all intervals in this subtree.
        /// </summary>
        /// <value>The maximum end value in the subtree rooted at this node.</value>
        public int MaxEnd { get; set; }

        /// <summary>
        /// Gets or sets the left child node.
        /// </summary>
        /// <value>The left child of this node, or null if no left child exists.</value>
        public IntervalTreeNode? Left { get; set; }

        /// <summary>
        /// Gets or sets the right child node.
        /// </summary>
        /// <value>The right child of this node, or null if no right child exists.</value>
        public IntervalTreeNode? Right { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntervalTreeNode"/> class.
        /// </summary>
        /// <param name="interval">The interval to store in this node.</param>
        /// <exception cref="ArgumentNullException">Thrown when interval is null.</exception>
        public IntervalTreeNode(Interval interval)
        {
            Interval = interval ?? throw new ArgumentNullException(nameof(interval));
            MaxEnd = interval.End;
            Left = null;
            Right = null;
        }

        /// <summary>
        /// Updates the MaxEnd value based on the current node and its children.
        /// </summary>
        /// <remarks>
        /// This method should be called after any structural changes to maintain
        /// the interval tree invariant.
        /// </remarks>
        public void UpdateMaxEnd()
        {
            MaxEnd = Interval.End;

            if (Left != null)
            {
                MaxEnd = Math.Max(MaxEnd, Left.MaxEnd);
            }

            if (Right != null)
            {
                MaxEnd = Math.Max(MaxEnd, Right.MaxEnd);
            }
        }

        /// <summary>
        /// Searches for intervals that overlap with the given interval.
        /// </summary>
        /// <param name="searchInterval">The interval to search for overlaps.</param>
        /// <returns>A list of overlapping intervals.</returns>
        /// <exception cref="ArgumentNullException">Thrown when searchInterval is null.</exception>
        public List<Interval> SearchOverlapping(Interval searchInterval)
        {
            if (searchInterval == null)
            {
                throw new ArgumentNullException(nameof(searchInterval));
            }

            var result = new List<Interval>();
            SearchOverlappingRecursive(searchInterval, result);
            return result;
        }

        /// <summary>
        /// Recursively searches for overlapping intervals in the subtree.
        /// </summary>
        /// <param name="searchInterval">The interval to search for.</param>
        /// <param name="result">The list to collect overlapping intervals.</param>
        private void SearchOverlappingRecursive(Interval searchInterval, List<Interval> result)
        {
            // Check if current interval overlaps
            if (Interval.OverlapsWith(searchInterval))
            {
                result.Add(Interval);
            }

            // Search left subtree if it might contain overlapping intervals
            if (Left != null && Left.MaxEnd >= searchInterval.Start)
            {
                Left.SearchOverlappingRecursive(searchInterval, result);
            }

            // Search right subtree if necessary
            if (Right != null && Interval.Start <= searchInterval.End)
            {
                Right.SearchOverlappingRecursive(searchInterval, result);
            }
        }

        /// <summary>
        /// Inserts a new interval into the interval tree.
        /// </summary>
        /// <param name="newInterval">The interval to insert.</param>
        /// <returns>The root of the tree after insertion.</returns>
        /// <exception cref="ArgumentNullException">Thrown when newInterval is null.</exception>
        public IntervalTreeNode Insert(Interval newInterval)
        {
            if (newInterval == null)
            {
                throw new ArgumentNullException(nameof(newInterval));
            }

            return InsertRecursive(newInterval);
        }

        /// <summary>
        /// Recursively inserts an interval into the tree.
        /// </summary>
        /// <param name="newInterval">The interval to insert.</param>
        /// <returns>The current node after insertion.</returns>
        private IntervalTreeNode InsertRecursive(Interval newInterval)
        {
            // Compare intervals based on start time
            if (newInterval.Start < Interval.Start)
            {
                if (Left == null)
                {
                    Left = new IntervalTreeNode(newInterval);
                }
                else
                {
                    Left.InsertRecursive(newInterval);
                }
            }
            else
            {
                if (Right == null)
                {
                    Right = new IntervalTreeNode(newInterval);
                }
                else
                {
                    Right.InsertRecursive(newInterval);
                }
            }

            // Update MaxEnd after insertion
            UpdateMaxEnd();
            return this;
        }

        /// <summary>
        /// Performs an in-order traversal of the interval tree.
        /// </summary>
        /// <returns>A list of intervals in sorted order by start time.</returns>
        public List<Interval> InOrderTraversal()
        {
            var result = new List<Interval>();
            InOrderTraversalRecursive(result);
            return result;
        }

        /// <summary>
        /// Recursively performs in-order traversal.
        /// </summary>
        /// <param name="result">The list to collect intervals during traversal.</param>
        private void InOrderTraversalRecursive(List<Interval> result)
        {
            Left?.InOrderTraversalRecursive(result);
            result.Add(Interval);
            Right?.InOrderTraversalRecursive(result);
        }

        /// <summary>
        /// Gets the height of the subtree rooted at this node.
        /// </summary>
        /// <returns>The height of the subtree.</returns>
        public int GetHeight()
        {
            int leftHeight = Left?.GetHeight() ?? 0;
            int rightHeight = Right?.GetHeight() ?? 0;
            return 1 + Math.Max(leftHeight, rightHeight);
        }

        /// <summary>
        /// Returns a string representation of the node.
        /// </summary>
        /// <returns>A string describing the node's interval and MaxEnd value.</returns>
        public override string ToString()
        {
            return $"Interval: {Interval}, MaxEnd: {MaxEnd}";
        }
    }
}