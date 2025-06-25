using IntervalTreeVisualizer.Models;

namespace IntervalTreeVisualizer.Services;

public class IntervalTreeService
{
    private readonly IntervalTree _tree = new();
    private readonly Timer _timer;
    private readonly List<Interval> _predefinedIntervals;
    private int _currentIndex = 0;
    private bool _isAutoAdding = false;

    public event Action? StateChanged;

    public IntervalTree Tree => _tree;

    public IntervalTreeService()
    {
        _timer = new Timer(AddNextInterval, null, Timeout.Infinite, Timeout.Infinite);
        _tree.TreeChanged += OnTreeChanged;
        
        // Initialize with some predefined intervals for demonstration
        _predefinedIntervals = new List<Interval>
        {
            new(15, 20),
            new(10, 30),
            new(17, 19),
            new(5, 20),
            new(12, 15),
            new(30, 40),
            new(35, 45),
            new(25, 30),
            new(50, 60),
            new(40, 70)
        };
    }

    public void AddInterval(int start, int end)
    {
        if (start >= end)
            return;

        var interval = new Interval(start, end);
        _tree.Insert(interval);
    }

    public void StartAutoAdd(int intervalMs = 2000)
    {
        if (_isAutoAdding) return;
        
        _isAutoAdding = true;
        _timer.Change(0, intervalMs);
    }

    public void StopAutoAdd()
    {
        _isAutoAdding = false;
        _timer.Change(Timeout.Infinite, Timeout.Infinite);
    }

    public void Clear()
    {
        _tree.Clear();
        _currentIndex = 0;
    }

    public List<Interval> SearchOverlapping(int start, int end)
    {
        var searchInterval = new Interval(start, end);
        return _tree.SearchOverlapping(searchInterval);
    }

    private void AddNextInterval(object? state)
    {
        if (_currentIndex < _predefinedIntervals.Count)
        {
            var interval = _predefinedIntervals[_currentIndex];
            _tree.Insert(new Interval(interval.Start, interval.End));
            _currentIndex++;
        }
        else
        {
            // Generate random intervals after predefined ones
            var random = new Random();
            var start = random.Next(1, 80);
            var length = random.Next(5, 25);
            AddInterval(start, start + length);
        }
    }

    private void OnTreeChanged()
    {
        StateChanged?.Invoke();
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}