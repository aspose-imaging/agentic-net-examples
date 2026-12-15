// HOW-TO: Create BMP Draw Scaled Line Using Graphics ScaleTransform in C# (Aspose.Imaging for .NET)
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
            string outputPath = "Output\\output.bmp";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(options, 200, 200))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Black, 2);
                graphics.DrawLine(pen, 10, 10, 100, 10);
                graphics.ScaleTransform(2.0f, 2.0f);
                graphics.DrawLine(pen, 10, 30, 100, 30);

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
 * 1. When you need to generate a BMP diagram with precise line dimensions and then enlarge part of the drawing programmatically in a C# application.
 * 2. When creating a simple blueprint or schematic where certain sections must be scaled without redrawing them manually.
 * 3. When producing test images for unit‑testing graphics pipelines that require both original and scaled line elements in the same bitmap.
 * 4. When building a reporting tool that adds annotated lines to BMP charts and doubles their length for emphasis using Aspose.Imaging.
 * 5. When automating the preparation of printable assets where a line must appear twice as long after a scaling transformation in .NET.
 */
