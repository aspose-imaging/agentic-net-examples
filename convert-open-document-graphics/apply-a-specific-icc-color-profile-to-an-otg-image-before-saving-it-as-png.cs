// HOW-TO: Convert OTG Vector Image to PNG with White Background in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\image.otg";
        string outputPath = "Output\\image.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (PngOptions pngOptions = new PngOptions())
                {
                    VectorRasterizationOptions rasterOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = image.Width,
                        PageHeight = image.Height
                    };
                    pngOptions.VectorRasterizationOptions = rasterOptions;

                    image.Save(outputPath, pngOptions);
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
 * 1. When a developer needs to render an OTG vector graphic as a raster PNG for web display, preserving dimensions and adding a white background.
 * 2. When integrating Aspose.Imaging into a .NET application to batch‑convert proprietary OTG files to PNG for compatibility with browsers that do not support OTG.
 * 3. When generating thumbnail previews of OTG drawings in a Windows service and saving them as PNG files with consistent page size.
 * 4. When creating a PDF‑to‑image pipeline that extracts vector pages in OTG format and outputs them as PNGs for inclusion in reports.
 * 5. When building an automated asset pipeline that converts design assets from OTG to PNG while ensuring the output uses the original image width and height.
 */
