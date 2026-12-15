// HOW-TO: Apply Zero Opacity Alpha Blend to Preserve Background Image in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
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
        string backgroundPath = "background.png";
        string overlayPath = "overlay.png";
        string outputPath = "output/result.png";

        try
        {
            if (!File.Exists(backgroundPath))
            {
                Console.Error.WriteLine($"File not found: {backgroundPath}");
                return;
            }

            if (!File.Exists(overlayPath))
            {
                Console.Error.WriteLine($"File not found: {overlayPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage background = (RasterImage)Image.Load(backgroundPath))
            using (RasterImage overlay = (RasterImage)Image.Load(overlayPath))
            {
                Point location = new Point(0, 0);
                background.Blend(location, overlay, overlay.Bounds, 0);
                PngOptions options = new PngOptions { Source = new FileCreateSource(outputPath, false) };
                background.Save(outputPath, options);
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
 * 1. When you need to test that overlaying an image with 0% opacity does not alter the original background in a C# imaging workflow.
 * 2. When you want to programmatically verify that an alpha‑blended PNG overlay leaves the underlying image unchanged before applying real opacity values.
 * 3. When building automated image processing pipelines that must ensure a background remains intact while placeholders are blended with zero opacity.
 * 4. When debugging custom watermarking logic and you need a baseline where the watermark is applied with full transparency to confirm no side effects.
 * 5. When creating unit tests for Aspose.Imaging blend operations to confirm that a zero‑opacity blend operation is a no‑op on the source raster.
 */
