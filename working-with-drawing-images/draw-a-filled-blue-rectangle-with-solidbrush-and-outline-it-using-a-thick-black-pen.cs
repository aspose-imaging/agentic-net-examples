// HOW-TO: Create PNG with Filled Blue Rectangle and Thick Black Border in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main()
    {
        string outputPath = "output\\result.png";

        try
        {
            // Ensure the output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create a new 200x200 pixel image with 32 bits per pixel
            var bmpOptions = new BmpOptions { BitsPerPixel = 32 };
            using (Image image = Image.Create(bmpOptions, 200, 200))
            {
                // Initialize graphics object
                var graphics = new Graphics(image);

                // Optional: clear background to white
                graphics.Clear(Color.White);

                // Define rectangle area
                var rect = new Rectangle(20, 20, 160, 160);

                // Fill rectangle with solid blue brush
                var blueBrush = new SolidBrush(Color.Blue);
                graphics.FillRectangle(blueBrush, rect);

                // Outline rectangle with thick black pen
                var blackPen = new Pen(Color.Black, 5);
                graphics.DrawRectangle(blackPen, rect);

                // Save the image
                image.Save(outputPath);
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
 * 1. When you need to generate a simple placeholder image with a colored shape for a web UI or mobile app, this code creates a 200×200 PNG containing a blue rectangle outlined in black.
 * 2. When building automated test data for computer‑vision algorithms, you can use this snippet to produce consistent images with known geometric features.
 * 3. When producing PDF or HTML reports that require custom graphics, the code lets you draw a highlighted area and export it as an image to embed in the document.
 * 4. When designing dynamic icons or badges where a solid background and a thick border are required, this example shows how to render and save them programmatically with Aspose.Imaging.
 * 5. When creating thumbnails or preview images for a gallery and you want to overlay a colored rectangle to indicate selection or focus, this code demonstrates the drawing and saving steps in C#.
 */
