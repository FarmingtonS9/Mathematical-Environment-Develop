using ScottPlot;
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

        LineSegment lineSegment1 = new LineSegment(point4, point3);
        LineSegment lineSegment2 = new LineSegment(point1, point5);

        Vector lineSegment1_Displacement = lineSegment1.CalcDisplacement();
        Vector lineSegment1_Displacement_reversed = lineSegment1.CalcNegativeDisplacement();

        Console.WriteLine($"Line segment: {lineSegment1}\nLine Segment Displacement: {lineSegment1_Displacement}\nLine Segment displacment reversed: {lineSegment1_Displacement_reversed}");

        Vector vector1 = point3.CalcVector(point4);
        double vector1_magnitude = vector1.CalcMagnitude();

        Vector vector1_reversed = point4.CalcVector(point3);
        double vector1_reversed_magnitude = vector1_reversed.CalcMagnitude();

        Console.WriteLine($"Vector: {vector1}, Magnitude: {vector1_magnitude}");
        Console.WriteLine($"[Reversed] Vector: {vector1_reversed}, Magnitude: {vector1_reversed_magnitude}");
        
        Point[] points = [point1, point2, point3, point4, point5, point6];
        LineSegment[] segments = [lineSegment1, lineSegment2];

        if (args.Contains("--3d"))
        {
            GeometryScene.Show(points, segments, openInBrowser: !args.Contains("--no-open"));
        }
        else
        {
            ShowGeometry_ScottPlot(points, segments);
        }
    }

    static void ShowGeometry_ScottPlot(Point[] points, LineSegment[] segments)
    {
        var views = new ScottPlot.Multiplot();
        views.AddPlots(3);
        views.Layout = new ScottPlot.MultiplotLayouts.Grid(rows: 1, columns: 3);

        DrawView(views.GetPlot(0), "X", "Y", point => (point.Position.X, point.Position.Y));
        DrawView(views.GetPlot(1), "X", "Z", point => (point.Position.X, point.Position.Z));
        DrawView(views.GetPlot(2), "Y", "Z", point => (point.Position.Y, point.Position.Z));

        string path = System.IO.Path.Combine(AppContext.BaseDirectory, "geometry.png");
        views.SavePng(path, 1500, 500);
        Console.WriteLine($"Graph saved to {path}");

        using var viewer = Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });

        void DrawView(
            ScottPlot.Plot plot, string horizontalAxis, string verticalAxis,
            Func<Point, (double Horizontal, double Vertical)> project)
        {
            plot.Title(horizontalAxis + verticalAxis);
            plot.XLabel(horizontalAxis);
            plot.YLabel(verticalAxis);
            plot.Axes.SquareUnits();

            foreach (LineSegment segment in segments)
            {
                var start = project(segment.InitialPoint);
                var end = project(segment.TerminalPoint);
                var line = plot.Add.Scatter(
                    new[] { start.Horizontal, end.Horizontal },
                    new[] { start.Vertical, end.Vertical });
                line.MarkerSize = 0;
            }

            var labelsByPosition = points
                .Select((point, index) => new { Position = project(point), Name = $"P{index + 1}" })
                .GroupBy(item => item.Position);

            var labelsPerRow = new Dictionary<double, int>();
            foreach (var group in labelsByPosition)
            {
                var (x, y) = group.Key;
                string names = string.Join(", ", group.Select(item => item.Name));
                plot.Add.Marker(x, y).Color = ScottPlot.Colors.Black;

                var label = plot.Add.Text(names, x, y);
                label.LabelAlignment = ScottPlot.Alignment.MiddleLeft;
                label.LabelFontSize = 14;
                label.OffsetX = 8;

                int labelsOnRow = labelsPerRow.GetValueOrDefault(y);
                label.OffsetY = -18 * labelsOnRow;
                labelsPerRow[y] = labelsOnRow + 1;
            }

            plot.Axes.Margins(0.20, 0.15);
        }
    }
}

// Describes the position of the element.
// Automatically resolves to Cartesian plane. Will determine if other coordinates are better at describing positions of elements.
class Position
{
    public double X { get; set; } = 0;
    public double Y { get; set; } = 0;
    public double Z { get; set; } = 0;

    public Position()
    {
        X = 0;
        Y = 0;
        Z = 0;
    }

    public Position(double x, double y)
    {
        X = x;
        Y = y;
        Z = 0;
    }

    public Position(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public override string ToString()
    {
        return $"({X}, {Y}, {Z})";
    }
}

// Vectors give a magnitude (size) and direction.
class Vector
{
    public double X { get; set; } = 0;
    public double Y { get; set; } = 0;
    public double Z { get; set; } = 0;

    public Vector()
    {
        X = 0;
        Y = 0;
        Z = 0;
    }

    public Vector(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public Vector(Vector vector)
    {
        X = vector.X;
        Y = vector.Y;
        Z = vector.Z;
    }

    public double CalcMagnitude()
    {
        return Math.Sqrt((X * X) + (Y * Y) + (Z * Z));
    }

    public override string ToString()
    {
        return $"({X}, {Y}, {Z})";
    }

    public static Vector operator +(Vector operand) => operand;

    public static Vector operator -(Vector operand) => new Vector(-operand.X, -operand.Y, -operand.Z);
}

class Point
{
    public Position Position { get; set; } = new Position();

    public Point() 
    {
        Position = new Position();
    }

    public Point(double x, double y)
    {
        Position = new Position(x, y);
    }

    public Point(double x, double y, double z)
    {
        Position = new Position(x, y, z);
    }

    public Point Origin()
    {
        return new Point();
    }

    public void SetToOrigin()
    {
        Position.X = 0;
        Position.Y = 0;
        Position.Z = 0;
    }

    public Vector CalcVector(Point point)
    {
        double diff_x = Position.X - point.Position.X;
        double diff_y = Position.Y - point.Position.Y;
        double diff_z = Position.Z - point.Position.Z;

        return new Vector(diff_x, diff_y, diff_z);
    }

    public override string ToString()
    {
        return $"(X: {Position.X}, Y: {Position.Y}, Z: {Position.Z})";
    }
}

class LineSegment
{
    public Point InitialPoint {  get; set; } = new Point();
    public Point TerminalPoint { get; set; } = new Point();

    public LineSegment(Vector vector)
    {
        Point terminal_point = new Point(vector.X, vector.Y, vector.Z);
        Point initial_point = new Point();

        InitialPoint = initial_point;
        TerminalPoint = terminal_point;
    }

    public LineSegment(Point initialPoint, Point terminalPoint)
    {
        InitialPoint = initialPoint;
        TerminalPoint = terminalPoint;
    }

    public Vector ToVector()
    {
        Vector vector = CalcDisplacement();

        return new Vector(vector);
    }

    public Vector CalcDisplacement()
    {
        double diff_x = TerminalPoint.Position.X - InitialPoint.Position.X;
        double diff_y = TerminalPoint.Position.Y - InitialPoint.Position.Y;
        double diff_z = TerminalPoint.Position.Z - InitialPoint.Position.Z;

        Vector displacement = new Vector(diff_x, diff_y, diff_z);

        return displacement;
    }

    public Vector CalcNegativeDisplacement()
    {
        return -CalcDisplacement();
    }

    public override string ToString()
    {
        return $"{InitialPoint}->{TerminalPoint}";
    }
}
