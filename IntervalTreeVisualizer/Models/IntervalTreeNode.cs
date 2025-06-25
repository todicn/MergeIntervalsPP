namespace IntervalTreeVisualizer.Models;

public class IntervalTreeNode
{
    public Interval Interval { get; set; }
    public int MaxEnd { get; set; }
    public IntervalTreeNode? Left { get; set; }
    public IntervalTreeNode? Right { get; set; }
    public int Height { get; set; }
    public string NodeColor { get; set; } = "#2c3e50";
    public bool IsHighlighted { get; set; } = false;

    public IntervalTreeNode(Interval interval)
    {
        Interval = interval;
        MaxEnd = interval.End;
        Height = 1;
    }

    public int GetBalance()
    {
        int leftHeight = Left?.Height ?? 0;
        int rightHeight = Right?.Height ?? 0;
        return leftHeight - rightHeight;
    }

    public void UpdateHeight()
    {
        int leftHeight = Left?.Height ?? 0;
        int rightHeight = Right?.Height ?? 0;
        Height = Math.Max(leftHeight, rightHeight) + 1;
    }

    public void UpdateMaxEnd()
    {
        MaxEnd = Interval.End;
        if (Left != null)
            MaxEnd = Math.Max(MaxEnd, Left.MaxEnd);
        if (Right != null)
            MaxEnd = Math.Max(MaxEnd, Right.MaxEnd);
    }

    public List<Interval> SearchOverlapping(Interval target)
    {
        var result = new List<Interval>();
        SearchOverlappingRecursive(target, result);
        return result;
    }

    private void SearchOverlappingRecursive(Interval target, List<Interval> result)
    {
        if (Interval.Overlaps(target))
        {
            result.Add(Interval);
        }

        if (Left != null && Left.MaxEnd >= target.Start)
        {
            Left.SearchOverlappingRecursive(target, result);
        }

        if (Right != null && Interval.Start <= target.End)
        {
            Right.SearchOverlappingRecursive(target, result);
        }
    }
}