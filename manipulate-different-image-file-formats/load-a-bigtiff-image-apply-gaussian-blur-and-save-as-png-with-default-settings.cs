// HOW-TO: Apply Gaussian Blur to BigTIFF and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.BigTiff;
using Aspose.Imaging.ImageOptions;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\big.tif";
            string outputPath = "Output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var bigTiff = (Aspose.Imaging.FileFormats.BigTiff.BigTiffImage)Aspose.Imaging.Image.Load(inputPath))
            {
                var raster = bigTiff as Aspose.Imaging.RasterImage;
                if (raster != null)
                {
                    var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.5);
                    raster.Filter(raster.Bounds, blurOptions);
                    raster.Save(outputPath, new PngOptions());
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
 * 1. When a GIS application needs to reduce noise in large satellite BigTIFF files before converting them to web‑friendly PNGs.
 * 2. When a medical imaging system wants to blur high‑resolution pathology scans stored as BigTIFF for anonymization prior to sharing as PNG.
 * 3. When a digital archiving workflow requires applying a softening filter to massive scanned documents in BigTIFF format and exporting them as PNG thumbnails.
 * 4. When a scientific visualization tool must preprocess large microscopy BigTIFF images with Gaussian blur to improve visual clarity before saving them as PNG for reports.
 * 5. When a batch processing script has to convert BigTIFF images to PNG while applying a blur effect to meet specific UI design guidelines.
 */
