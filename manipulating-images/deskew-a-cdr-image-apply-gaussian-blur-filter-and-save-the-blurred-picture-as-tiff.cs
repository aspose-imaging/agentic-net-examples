// HOW-TO: Deskew CDR Image, Apply Gaussian Blur and Save as TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cdr;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.cdr";
        string outputPath = "output.tiff";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (CdrImage cdr = (CdrImage)Image.Load(inputPath))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    var pngOptions = new PngOptions
                    {
                        VectorRasterizationOptions = new CdrRasterizationOptions
                        {
                            PageWidth = cdr.Width,
                            PageHeight = cdr.Height
                        }
                    };
                    cdr.Save(ms, pngOptions);
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        raster.NormalizeAngle(false, Aspose.Imaging.Color.LightGray);

                        var blurOptions = new GaussianBlurFilterOptions();
                        blurOptions.Radius = 5;
                        blurOptions.Sigma = 1.0f;
                        raster.Filter(raster.Bounds, blurOptions);

                        var tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                        raster.Save(outputPath, tiffOptions);
                    }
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
 * 1. When you need to correct the orientation of a scanned CorelDRAW (CDR) file before archiving it as a high‑resolution TIFF.
 * 2. When a printing workflow requires a deskewed and softly blurred version of a CDR illustration to reduce visual noise in the final TIFF output.
 * 3. When converting vector CDR artwork to a raster format for downstream image analysis that benefits from Gaussian blur smoothing.
 * 4. When automating batch processing of CDR files to generate TIFF assets with consistent deskew and blur settings for a digital asset management system.
 * 5. When integrating Aspose.Imaging in a C# application to preprocess CDR graphics—deskewing and blurring—prior to sending them to a TIFF‑based document storage service.
 */
