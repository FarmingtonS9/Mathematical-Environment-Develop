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

        Debug.Assert(point1.ToString() == point2.ToString();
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

    public Point(int x, int y)
    {
        X = x;
        Y = y;
        Z = 0;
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

