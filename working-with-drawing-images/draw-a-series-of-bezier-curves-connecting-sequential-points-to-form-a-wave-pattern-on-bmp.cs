// HOW-TO: Create a BMP Wave Pattern Using Bezier Curves in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";
            string outputDir = Path.GetDirectoryName(outputPath);
            if (string.IsNullOrEmpty(outputDir))
                outputDir = ".";
            Directory.CreateDirectory(outputDir);

            int width = 800;
            int height = 200;

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Aspose.Imaging.Pen pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Blue, 2);

                int waveCount = 5;
                int segmentWidth = width / waveCount;
                int amplitude = 50;
                int yMid = height / 2;

                for (int i = 0; i < waveCount; i++)
                {
                    int startX = i * segmentWidth;
                    int endX = (i + 1) * segmentWidth;

                    int ctrl1X = startX + segmentWidth / 4;
                    int ctrl2X = startX + 3 * segmentWidth / 4;
                    int ctrlY = (i % 2 == 0) ? yMid - amplitude : yMid + amplitude;

                    Point start = new Point(startX, yMid);
                    Point ctrl1 = new Point(ctrl1X, ctrlY);
                    Point ctrl2 = new Point(ctrl2X, ctrlY);
                    Point end = new Point(endX, yMid);

                    graphics.DrawBezier(pen, start, ctrl1, ctrl2, end);
                }

                image.Save();
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate a custom wave‑shaped background image in BMP format for a desktop application UI.
 * 2. When you want to programmatically draw smooth Bezier curves to represent audio waveforms or signal data in C#.
 * 3. When you are creating procedural graphics for a game or simulation and require a lightweight BMP sprite with a repeating wave pattern.
 * 4. When you need to export vector‑style wave illustrations to BMP for printing or legacy systems that only support raster formats.
 * 5. When you are automating the production of banner graphics that contain stylized wave lines using Aspose.Imaging’s drawing API.
 */
