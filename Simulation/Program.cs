using System;
using System.Diagnostics;

namespace Simulation;

class Simulation
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World");

        Point point1 = new Point(2, 3);
        Point point2 = new Point(2, 3, 0);
        Point point3 = new Point(2, 3, 4);
        Point point4 = new Point(0.5, 0.5);
        Point point5 = new Point(1.0/3, 1.0/3);
        Point point6 = new Point().Origin();

        //Point midpoint1 = point3 - point2;

        Debug.Assert(point1.ToString() == point2.ToString());
        Debug.Assert(point1.ToString() != point3.ToString());

        Console.WriteLine($"Point 6: {point6}");

        //Console.WriteLine($"Mid point between {point2} and {point3} is {point3 - point2}");
    }
}

class Point
{
    public double X { get; set; } = 0;
    public double Y { get; set; } = 0;
    public double Z { get; set; } = 0;

    public Point()
    {

    }

    public Point(double x, double y)
    {
        X = x;
        Y = y;
        Z = 0;
    }

    public Point(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public Point Origin()
    {
        return new Point();
    }

    public void SetToOrigin()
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

class LineSegment
{
    public Point InitialPoint {  get; set; } = new Point();
    public Point TerminalPoint { get; set; } = new Point();

    public LineSegment(Point initialPoint, Point terminalPoint)
    {
        InitialPoint = initialPoint;
        TerminalPoint = terminalPoint;
    }
}