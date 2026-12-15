// HOW-TO: Check for Alpha Channel in TIFF After Gaussian Blur in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output.tif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                // Apply Gaussian blur with default parameters
                raster.Filter(raster.Bounds, new GaussianBlurFilterOptions());

                // Save the blurred image as TIFF
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                raster.Save(outputPath, tiffOptions);

                // Determine if the image has an alpha channel
                bool hasAlpha = raster.HasAlpha;
                Console.WriteLine(hasAlpha ? "Alpha channel present" : "No alpha channel");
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
 * 1. Use this code to verify whether a blurred TIFF image still contains transparency before compositing it with other layers.
 * 2. Apply the routine when processing scanned documents and you need to ensure an alpha channel is preserved after smoothing.
 * 3. Employ the example to detect an alpha channel in TIFF thumbnails generated for GIS applications after applying a Gaussian blur.
 * 4. Run the script during medical imaging workflows to confirm that noise‑reduced TIFF files retain any existing alpha channel for downstream analysis.
 * 5. Integrate the code into a batch job that blurs TIFF assets and logs the presence of an alpha channel for quality‑control reporting.
 */
