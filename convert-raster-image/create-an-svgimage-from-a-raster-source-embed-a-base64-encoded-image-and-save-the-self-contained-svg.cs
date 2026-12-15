// HOW-TO: Create Self‑Contained SVG from PNG with Embedded Base64 Image in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-09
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
            string inputPath = "Input/raster.png";
            string outputPath = "Output/embedded.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image raster = Image.Load(inputPath))
            {
                int width = raster.Width;
                int height = raster.Height;

                var svgOptions = new SvgOptions();

                using (Image svg = Image.Create(svgOptions, width, height))
                {
                    Graphics graphics = new Graphics(svg);
                    graphics.Clear(Color.White);
                    graphics.DrawImage(raster, new Point(0, 0));
                    svg.Save(outputPath);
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
 * 1. When you need to embed a PNG into an SVG for a web page so the graphic is self‑contained and requires no external image files.
 * 2. When generating printable SVG assets from raster logos and want the image data encoded directly to avoid broken links in PDF or print workflows.
 * 3. When creating SVG thumbnails of user‑uploaded photos in a C# application and need the thumbnail to include the original image without separate storage.
 * 4. When exporting charts or diagrams as SVGs that include background raster textures, ensuring the SVG file remains portable across different systems.
 * 5. When building an email template that uses SVG graphics with embedded images to guarantee consistent rendering in email clients that block external resources.
 */
