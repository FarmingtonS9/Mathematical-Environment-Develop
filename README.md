# Simulation

Run the interactive Plotly scene from the repository root:

```powershell
dotnet run --project Simulation -- --3d
```

Drag to rotate, scroll to zoom, and hover over a point to see its label and coordinates. The program saves `geometry-3d.html` alongside the executable and opens it in your browser. The HTML includes Plotly.js and works offline. Add `--no-open` after `--3d` to generate the file without opening a browser.

Run `dotnet run --project Simulation` for the ScottPlot XY, XZ, and YZ projections.
