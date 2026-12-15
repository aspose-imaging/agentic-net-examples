// HOW-TO: Create 250x250 BMP With Bezier Curve And Save To MemoryStream In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded output path (used only for directory creation)
            string outputPath = "output.bmp";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Create BMP image with desired dimensions
            BmpOptions bmpOptions = new BmpOptions();

            using (Image image = Image.Create(bmpOptions, 250, 250))
            {
                // Obtain graphics object for drawing
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                // Define pen for the Bezier curve
                Pen pen = new Pen(Aspose.Imaging.Color.Blue, 2);

                // Define four control points for the Bezier curve
                PointF p1 = new PointF(20, 200);
                PointF p2 = new PointF(80, 20);
                PointF p3 = new PointF(170, 20);
                PointF p4 = new PointF(230, 200);

                // Draw the Bezier curve
                graphics.DrawBezier(pen, p1, p2, p3, p4);

                // Export the image to a MemoryStream
                using (MemoryStream ms = new MemoryStream())
                {
                    image.Save(ms, bmpOptions);
                    // The MemoryStream now contains the BMP data.
                }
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
 * 1. When you need to generate a BMP thumbnail that includes a custom Bezier‑shaped overlay and transmit it directly over a network without creating a temporary file.
 * 2. When an application must create a bitmap image on the fly for a PDF report and embed a smooth curve drawn from specific control points.
 * 3. When a game engine requires a procedural texture with a blue Bezier path and the image data must be kept in memory for further processing.
 * 4. When a web service creates dynamic graphics for email signatures, drawing a curve and returning the BMP bytes as a MemoryStream.
 * 5. When you want to programmatically produce a 250 × 250 bitmap for unit tests that validates drawing APIs without accessing the file system.
 */
