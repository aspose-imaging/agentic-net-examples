// HOW-TO: Apply Median Filter to ODG Image and Convert to JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.odg";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image vectorImage = Image.Load(inputPath))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    PngOptions pngOptions = new PngOptions();
                    vectorImage.Save(ms, pngOptions);
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));

                        JpegOptions jpegOptions = new JpegOptions();
                        jpegOptions.Source = new FileCreateSource(outputPath, false);
                        raster.Save(outputPath, jpegOptions);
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
 * 1. When you need to reduce noise in a scanned ODG diagram before delivering it as a compressed JPEG for web publishing.
 * 2. When converting vector ODG drawings to raster JPEGs while applying a median filter to preserve edge detail in a document management system.
 * 3. When automating batch processing of ODG files to generate JPEG thumbnails with built‑in noise smoothing using Aspose.Imaging in a C# application.
 * 4. When preparing ODG artwork for email attachments, applying a median filter to improve visual quality before saving as a JPEG.
 * 5. When integrating image preprocessing into a C# workflow that loads ODG files, filters them, and stores the result as JPEG for downstream machine‑learning analysis.
 */
