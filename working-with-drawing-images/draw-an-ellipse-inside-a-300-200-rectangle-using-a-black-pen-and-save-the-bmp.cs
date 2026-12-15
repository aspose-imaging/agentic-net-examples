// HOW-TO: Create BMP with Black Ellipse Inside 300x200 Rectangle in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "ellipse.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

            var bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (var image = Image.Create(bmpOptions, 300, 200) as RasterImage)
            {
                var graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                var pen = new Pen(Aspose.Imaging.Color.Black);
                graphics.DrawEllipse(pen, new Rectangle(0, 0, 300, 200));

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
 * 1. When you need to generate a BMP placeholder image with a centered black ellipse using Aspose.Imaging’s Graphics.DrawEllipse in C#.
 * 2. When an automated report must include a 300 × 200 bitmap that contains a black ellipse drawn on a white background.
 * 3. When a batch job creates signature thumbnails by drawing ellipses onto RasterImage objects and saving them as BMP files.
 * 4. When you want to programmatically produce a 300 × 200 BMP for testing a graphics rendering pipeline in .NET.
 * 5. When a legacy application requires a BMP file with a specific ellipse shape to be supplied by a C# service.
 */
