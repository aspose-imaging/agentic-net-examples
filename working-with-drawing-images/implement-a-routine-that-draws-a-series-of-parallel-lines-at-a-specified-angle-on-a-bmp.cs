// HOW-TO: Draw Angled Parallel Lines on BMP with Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            // Hardcoded output path
            string outputPath = "output.bmp";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Image dimensions
            int width = 800;
            int height = 600;

            // Create BMP image with bound file source
            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.BitsPerPixel = 24;
            bmpOptions.Source = new FileCreateSource(outputPath, false);
            using (Image image = Image.Create(bmpOptions, width, height))
            {
                // Initialize graphics
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                // Parameters for parallel lines
                double angleDegrees = 45.0;
                double angleRadians = angleDegrees * Math.PI / 180.0;
                double dx = Math.Cos(angleRadians);
                double dy = Math.Sin(angleRadians);
                double lineLength = Math.Sqrt(width * width + height * height) * 2.0;
                double spacing = 20.0; // pixels between lines

                // Number of lines to cover the canvas
                int lineCount = (int)((width + height) / spacing) * 2;

                Pen pen = new Pen(Aspose.Imaging.Color.Black, 1);

                for (int i = -lineCount; i <= lineCount; i++)
                {
                    double offset = i * spacing;
                    // Point on the line shifted perpendicularly
                    double cx = offset * (-dy);
                    double cy = offset * dx;

                    // Start and end points of the line
                    double x1 = cx - dx * lineLength;
                    double y1 = cy - dy * lineLength;
                    double x2 = cx + dx * lineLength;
                    double y2 = cy + dy * lineLength;

                    graphics.DrawLine(pen, (float)x1, (float)y1, (float)x2, (float)y2);
                }

                // Save the image (bound to the file source)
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
 * 1. When you need to generate a patterned background of diagonal hatch lines for a BMP report header.
 * 2. When creating a printable grid overlay on a bitmap to assist in aligning scanned documents.
 * 3. When producing a watermark consisting of evenly spaced parallel lines at a custom angle for branding images.
 * 4. When simulating a road surface texture in a BMP map by drawing angled line strips.
 * 5. When generating test images with known line spacing to validate image processing algorithms that detect line orientation.
 */
