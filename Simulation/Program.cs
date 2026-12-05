using System;

namespace Simulation;

class Simulation
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World");

        Point point1 = new Point();
        Point point2 = new Point(1, 2, 4);

        var point_list = new List<Point>();
        point_list.Add(point1);
        point_list.Add(point2);

        Console.WriteLine(point1);
        Console.WriteLine(point2);

        Line line = new Line(point_list);

        Console.WriteLine(line);

    }
}

class Point
{
    public int X { get; set; } = 0;
    public int Y { get; set; } = 0;
    public int Z { get; set; } = 0;

    public Point()
    {

    }

    public Point(int x, int y, int z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public void UpdateXY(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void UpdateXZ(int x, int z)
    {
        X = x;
        Z = z;
    }

    public void UpdateYZ(int y, int z)
    {
        Y = y;
        Z = z;
    }

    public void Origin()
    {
        X = 0;
        Y = 0;
        Z = 0;
    }

    public override string ToString()
    {
        return $"(X: {X}, Y: {Y}, Z: {Z})";
    }
}

class Line : Point
{
    private List<Point> point_list;

    public Point[] Point { get; set; }

    public Line(Point[] point_list)
    {
        Point = point_list;
    }

    public Line(List<Point> point_list)
    {
        this.point_list = point_list;
    }
}

