using Giraffe.ViewEngine;
using Microsoft.FSharp.Collections;
using Plotly.NET;
using Chart = Plotly.NET.CSharp.Chart;

namespace Simulation;

static class GeometryScene
{
    public static void Show(Point[] points, LineSegment[] segments, bool openInBrowser)
    {
        var markers = points
            .Select((point, index) => new { Position = (point.Position.X, point.Position.Y, point.Position.Z), Name = $"P{index + 1}" })
            .GroupBy(point => point.Position)
            .Select(group => new { Position = group.Key, Label = string.Join(", ", group.Select(point => point.Name)) })
            .ToArray();

        var traces = new List<GenericChart>
        {
            Chart.Point3D<double, double, double, string>(
                markers.Select(marker => marker.Position.X),
                markers.Select(marker => marker.Position.Y),
                markers.Select(marker => marker.Position.Z),
                Name: "Points",
                MultiText: markers.Select(marker => marker.Label).ToArray())
        };

        for (int i = 0; i < segments.Length; i++)
        {
            Point start = segments[i].InitialPoint;
            Point end = segments[i].TerminalPoint;
            traces.Add(Chart.Line3D<double, double, double, string>(
                new[] { start.Position.X, end.Position.X },
                new[] { start.Position.Y, end.Position.Y },
                new[] { start.Position.Z, end.Position.Z },
                Name: $"Segment {i + 1}",
                LineWidth: 5.0));
        }

        GenericChart chart = Chart.Combine(traces);
        chart = Plotly.NET.Chart.WithSceneStyle(AspectMode: StyleParam.AspectMode.Data).Invoke(chart);
        chart = Plotly.NET.Chart.WithDisplayOptionsStyle(PlotlyJSReference: PlotlyJSReference.Full).Invoke(chart);
        var pageStyle = HtmlElements.rawText("""
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <style>
                body {
                    margin: 0;
                    min-height: 100dvh;
                    display: grid;
                    place-items: center;
                }
                body > div {
                    width: min(1000px, calc(100vw - 2rem));
                    height: min(720px, calc(100dvh - 2rem));
                }
            </style>
            """);
        chart = chart.WithAdditionalHeadTags(ListModule.OfSeq(new[] { pageStyle }));

        string path = Path.Combine(AppContext.BaseDirectory, "geometry-3d.html");
        Plotly.NET.CSharp.GenericChartExtensions.SaveHtml(chart, path, OpenInBrowser: openInBrowser);
        Console.WriteLine($"3D graph saved to {path}");
    }
}
