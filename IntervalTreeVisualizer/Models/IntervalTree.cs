namespace IntervalTreeVisualizer.Models;

public class IntervalTree
{
    public IntervalTreeNode? Root { get; private set; }
    public List<string> OperationLog { get; private set; } = new();
    private int _nextId = 1;

    public event Action? TreeChanged;

    public void Insert(Interval interval)
    {
        interval.Id = _nextId++;
        interval.Color = GenerateRandomColor();
        OperationLog.Add($"Inserting interval {interval}");
        Root = InsertRecursive(Root, interval);
        TreeChanged?.Invoke();
    }

    private IntervalTreeNode InsertRecursive(IntervalTreeNode? node, Interval interval)
    {
        // Standard BST insertion
        if (node == null)
        {
            return new IntervalTreeNode(interval);
        }

        if (interval.Start < node.Interval.Start)
        {
            node.Left = InsertRecursive(node.Left, interval);
        }
        else if (interval.Start > node.Interval.Start)
        {
            node.Right = InsertRecursive(node.Right, interval);
        }
        else // Equal start times
        {
            if (interval.End <= node.Interval.End)
            {
                node.Left = InsertRecursive(node.Left, interval);
            }
            else
            {
                node.Right = InsertRecursive(node.Right, interval);
            }
        }

        // Update height and max end
        node.UpdateHeight();
        node.UpdateMaxEnd();

        // Perform AVL rotations
        return PerformRotations(node);
    }

    private IntervalTreeNode PerformRotations(IntervalTreeNode node)
    {
        int balance = node.GetBalance();

        // Left Left Case
        if (balance > 1 && node.Left != null && node.Left.GetBalance() >= 0)
        {
            return RotateRight(node);
        }

        // Right Right Case
        if (balance < -1 && node.Right != null && node.Right.GetBalance() <= 0)
        {
            return RotateLeft(node);
        }

        // Left Right Case
        if (balance > 1 && node.Left != null && node.Left.GetBalance() < 0)
        {
            node.Left = RotateLeft(node.Left);
            return RotateRight(node);
        }

        // Right Left Case
        if (balance < -1 && node.Right != null && node.Right.GetBalance() > 0)
        {
            node.Right = RotateRight(node.Right);
            return RotateLeft(node);
        }

        return node;
    }

    private IntervalTreeNode RotateRight(IntervalTreeNode y)
    {
        IntervalTreeNode x = y.Left!;
        IntervalTreeNode? T2 = x.Right;

        // Perform rotation
        x.Right = y;
        y.Left = T2;

        // Update heights and max ends
        y.UpdateHeight();
        y.UpdateMaxEnd();
        x.UpdateHeight();
        x.UpdateMaxEnd();

        return x;
    }

    private IntervalTreeNode RotateLeft(IntervalTreeNode x)
    {
        IntervalTreeNode y = x.Right!;
        IntervalTreeNode? T2 = y.Left;

        // Perform rotation
        y.Left = x;
        x.Right = T2;

        // Update heights and max ends
        x.UpdateHeight();
        x.UpdateMaxEnd();
        y.UpdateHeight();
        y.UpdateMaxEnd();

        return y;
    }

    public List<Interval> SearchOverlapping(Interval target)
    {
        if (Root == null) return new List<Interval>();
        return Root.SearchOverlapping(target);
    }

    public List<IntervalTreeNode> GetAllNodes()
    {
        var nodes = new List<IntervalTreeNode>();
        if (Root != null)
        {
            GetAllNodesRecursive(Root, nodes);
        }
        return nodes;
    }

    private void GetAllNodesRecursive(IntervalTreeNode node, List<IntervalTreeNode> nodes)
    {
        nodes.Add(node);
        if (node.Left != null)
            GetAllNodesRecursive(node.Left, nodes);
        if (node.Right != null)
            GetAllNodesRecursive(node.Right, nodes);
    }

    public void Clear()
    {
        Root = null;
        OperationLog.Clear();
        _nextId = 1;
        TreeChanged?.Invoke();
    }

    private string GenerateRandomColor()
    {
        var colors = new[] { "#e74c3c", "#3498db", "#2ecc71", "#f39c12", "#9b59b6", "#1abc9c", "#e67e22", "#34495e" };
        var random = new Random();
        return colors[random.Next(colors.Length)];
    }
}