namespace IntervalTreeVisualizer.Models;

public class Interval
{
    public int Start { get; set; }
    public int End { get; set; }
    public string Color { get; set; } = "#3498db";
    public int Id { get; set; }

    public Interval() { }

    public Interval(int start, int end, int id = 0)
    {
        Start = start;
        End = end;
        Id = id;
    }

    public bool Overlaps(Interval other)
    {
        return Start <= other.End && End >= other.Start;
    }

    public bool Contains(int point)
    {
        return Start <= point && point <= End;
    }

    public override string ToString()
    {
        return $"[{Start}, {End}]";
    }

    public override bool Equals(object? obj)
    {
        if (obj is Interval other)
        {
            return Start == other.Start && End == other.End && Id == other.Id;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Start, End, Id);
    }
}