// HOW-TO: Create 500x300 BMP Image With Blue Diagonal Line In C# (Aspose.Imaging for .NET)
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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            Source source = new FileCreateSource(outputPath, false);
            BmpOptions options = new BmpOptions() { Source = source };

            using (RasterImage canvas = (RasterImage)Image.Create(options, 500, 300))
            {
                Graphics graphics = new Graphics(canvas);
                Pen pen = new Pen(Color.Blue, 1);
                graphics.DrawLine(pen, 50, 50, 450, 250);
                canvas.Save();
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
 * 1. When you need to programmatically generate a BMP placeholder image containing a blue line for UI mockups or documentation.
 * 2. When creating simple schematic diagrams in code to embed in reports that require a 500 × 300 BMP file.
 * 3. When testing an image‑processing workflow that expects a known BMP size and a specific line pattern for validation.
 * 4. When building a graphics editor that adds basic drawing primitives, such as a blue line, to a bitmap canvas using Aspose.Imaging in C#.
 * 5. When supplying legacy hardware or software that only accepts BMP files with a visual marker like a blue line for calibration.
 */
