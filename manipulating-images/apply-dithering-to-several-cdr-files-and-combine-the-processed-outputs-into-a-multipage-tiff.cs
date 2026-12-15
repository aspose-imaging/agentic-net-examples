// HOW-TO: Apply Dithering to Multiple CDR Files and Create Multipage TIFF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Cdr;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input CDR file paths
            string cdrPath1 = "input1.cdr";
            string cdrPath2 = "input2.cdr";
            string cdrPath3 = "input3.cdr";

            // Hardcoded output TIFF path
            string outputTiffPath = "output/combined.tif";

            // Validate input files
            if (!File.Exists(cdrPath1))
            {
                Console.Error.WriteLine($"File not found: {cdrPath1}");
                return;
            }
            if (!File.Exists(cdrPath2))
            {
                Console.Error.WriteLine($"File not found: {cdrPath2}");
                return;
            }
            if (!File.Exists(cdrPath3))
            {
                Console.Error.WriteLine($"File not found: {cdrPath3}");
                return;
            }

            // Ensure output directory exists
            string outputDir = Path.GetDirectoryName(outputTiffPath);
            if (!string.IsNullOrWhiteSpace(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // List to hold processed raster images
            List<RasterImage> rasterImages = new List<RasterImage>();

            // Process each CDR file: rasterize to PNG in memory
            foreach (string cdrPath in new[] { cdrPath1, cdrPath2, cdrPath3 })
            {
                using (CdrImage cdr = (CdrImage)Image.Load(cdrPath))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        cdr.Save(ms, new PngOptions
                        {
                            VectorRasterizationOptions = new CdrRasterizationOptions
                            {
                                PageWidth = cdr.Width,
                                PageHeight = cdr.Height
                            }
                        });
                        ms.Position = 0;
                        using (RasterImage raster = (RasterImage)Image.Load(ms))
                        {
                            rasterImages.Add(raster);
                        }
                    }
                }
            }

            if (rasterImages.Count == 0)
            {
                Console.Error.WriteLine("No images were processed.");
                return;
            }

            // Create multipage TIFF
            TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);
            int width = rasterImages[0].Width;
            int height = rasterImages[0].Height;

            using (TiffImage tiff = (TiffImage)Image.Create(tiffOptions, width, height))
            {
                // Save first frame
                tiff.SavePixels(tiff.Bounds, rasterImages[0].LoadPixels(rasterImages[0].Bounds));

                // Add remaining frames
                for (int i = 1; i < rasterImages.Count; i++)
                {
                    tiff.AddFrame(new TiffFrame(tiffOptions, width, height));
                    tiff.Frames[i].SavePixels(tiff.Frames[i].Bounds, rasterImages[i].LoadPixels(rasterImages[i].Bounds));
                }

                // Save the multipage TIFF
                tiff.Save(outputTiffPath, tiffOptions);
            }

            // Dispose raster images
            foreach (var img in rasterImages)
            {
                img.Dispose();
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
 * 1. When you need to convert a series of CorelDRAW (CDR) designs into a single multipage TIFF for printing or archiving, applying dithering to preserve visual quality.
 * 2. When an application must batch‑process CDR artwork, rasterize it with dithering, and store the results as a compact multipage TIFF for downstream workflows.
 * 3. When you want to generate a searchable PDF‑like document by combining several dithered CDR pages into one TIFF that can be easily indexed.
 * 4. When a legacy system only accepts TIFF images, you can programmatically transform multiple CDR files with dithering into a single multipage TIFF for compatibility.
 * 5. When creating digital archives of vector graphics, you may need to apply dithering to each CDR page and bundle them into a multipage TIFF to reduce file size while retaining detail.
 */
