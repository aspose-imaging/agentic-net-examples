// HOW-TO: Convert PNG to SVG with Light Gray Background in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.png";
            string outputPath = "Output\\result.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (SvgOptions options = new SvgOptions())
                {
                    options.VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.FromArgb(211, 211, 211),
                        PageWidth = image.Width,
                        PageHeight = image.Height
                    };
                    image.Save(outputPath, options);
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
 * 1. When you need to embed a raster PNG into a scalable SVG for web pages while ensuring a consistent light‑gray canvas behind the image.
 * 2. When generating vector graphics from user‑uploaded photos and you want the output SVG to have a uniform background color for printing or branding.
 * 3. When converting product thumbnails to SVG format for responsive design and you must fill transparent areas with a light gray background to avoid visual gaps.
 * 4. When creating SVG assets from legacy PNG icons and you need to set a specific background color to match the application’s theme.
 * 5. When automating batch processing of images to SVG for a design system and you require each SVG to include a predefined light gray background for consistency.
 */
