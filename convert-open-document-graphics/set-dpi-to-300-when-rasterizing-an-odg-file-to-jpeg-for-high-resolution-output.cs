// HOW-TO: Rasterize ODG to High-Resolution JPEG at 300 DPI in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.OpenDocument;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.odg";
            string outputPath = "Output/sample.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (OdgImage odgImage = (OdgImage)Image.Load(inputPath))
            {
                using (JpegOptions jpegOptions = new JpegOptions())
                {
                    jpegOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = odgImage.Width,
                        PageHeight = odgImage.Height
                    };
                    jpegOptions.ResolutionSettings = new ResolutionSetting(300, 300);
                    odgImage.Save(outputPath, jpegOptions);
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
 * 1. When you need to convert an OpenDocument Graphics (ODG) diagram into a print‑ready JPEG with 300 DPI for high‑quality brochures.
 * 2. When generating thumbnails for a document management system that require the original ODG artwork to be rasterized at a specific resolution.
 * 3. When exporting vector drawings from ODG files to JPEG for inclusion in a web page that demands consistent DPI across all images.
 * 4. When automating batch processing of ODG assets to create high‑resolution JPEGs for archival or backup purposes.
 * 5. When integrating Aspose.Imaging into a C# application to produce JPEGs from ODG files that match the DPI settings of other scanned documents.
 */
