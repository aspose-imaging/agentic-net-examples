// HOW-TO: Check If a Point Is Inside a GraphicsPath in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/result.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create a GraphicsPath and add a rectangle shape
            GraphicsPath graphicsPath = new GraphicsPath();
            Figure figure = new Figure();

            // Define rectangle shape (e.g., at (20,20) with size 100x100)
            RectangleF rect = new RectangleF(20f, 20f, 100f, 100f);
            RectangleShape rectangleShape = new RectangleShape(rect);
            figure.AddShape(rectangleShape);

            graphicsPath.AddFigure(figure);

            // Point to test
            PointF testPoint = new PointF(50f, 50f);
            bool isInside = graphicsPath.IsVisible(testPoint);

            // Write result to output file
            string result = $"Point ({testPoint.X}, {testPoint.Y}) inside path: {isInside}";
            File.WriteAllText(outputPath, result);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to perform hit‑testing on vector shapes to determine if a mouse click falls inside a drawn rectangle.
 * 2. When building an interactive image editor that must highlight objects only when the cursor is within their boundaries.
 * 3. When creating a custom map overlay where you must verify whether a geographic coordinate lies inside a defined region.
 * 4. When implementing collision detection in a game that uses Aspose.Imaging graphics paths for sprite boundaries.
 * 5. When generating reports that log whether specific points of interest are contained within annotated diagram areas.
 */
