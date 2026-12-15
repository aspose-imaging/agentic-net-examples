// HOW-TO: Adjust Gamma of Multiple CDR Files and Create Multipage TIFF in C# (Aspose.Imaging for .NET)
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

            // Hardcoded output TIFF path
            string outputPath = "output\\result.tif";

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

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // List to hold rasterized images
            List<RasterImage> rasterImages = new List<RasterImage>();

            // Process first CDR file
            using (CdrImage cdr1 = (CdrImage)Image.Load(cdrPath1))
            {
                using (MemoryStream ms1 = new MemoryStream())
                {
                    var pngOptions1 = new PngOptions
                    {
                        VectorRasterizationOptions = new CdrRasterizationOptions
                        {
                            PageWidth = cdr1.Width,
                            PageHeight = cdr1.Height
                        }
                    };
                    cdr1.Save(ms1, pngOptions1);
                    ms1.Position = 0;
                    RasterImage raster1 = (RasterImage)Image.Load(ms1);
                    raster1.AdjustGamma(1.2f);
                    rasterImages.Add(raster1);
                }
            }

            // Process second CDR file
            using (CdrImage cdr2 = (CdrImage)Image.Load(cdrPath2))
            {
                using (MemoryStream ms2 = new MemoryStream())
                {
                    var pngOptions2 = new PngOptions
                    {
                        VectorRasterizationOptions = new CdrRasterizationOptions
                        {
                            PageWidth = cdr2.Width,
                            PageHeight = cdr2.Height
                        }
                    };
                    cdr2.Save(ms2, pngOptions2);
                    ms2.Position = 0;
                    RasterImage raster2 = (RasterImage)Image.Load(ms2);
                    raster2.AdjustGamma(1.2f);
                    rasterImages.Add(raster2);
                }
            }

            // Create multipage TIFF from raster images
            using (TiffImage tiff = new TiffImage(new TiffFrame(rasterImages[0])))
            {
                for (int i = 1; i < rasterImages.Count; i++)
                {
                    tiff.AddPage(new TiffFrame(rasterImages[i]));
                }

                var tiffOptions = new TiffOptions(TiffExpectedFormat.TiffJpegRgb);
                tiff.Save(outputPath, tiffOptions);
            }

            // Dispose raster images
            foreach (var raster in rasterImages)
            {
                raster.Dispose();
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
 * 1. When you need to correct the brightness of several CorelDRAW (CDR) illustrations before archiving them as a single multipage TIFF document.
 * 2. When an automated workflow must rasterize vector CDR pages to PNG, apply gamma correction, and then merge them into a searchable multi‑page TIFF for printing or OCR.
 * 3. When a batch conversion tool has to ensure consistent color appearance across multiple CDR assets by adjusting gamma and packaging them into one TIFF file for distribution.
 * 4. When a document management system requires storing edited CDR graphics as a single high‑resolution TIFF while preserving page order and applying gamma adjustments for visual fidelity.
 * 5. When a .NET application needs to programmatically load CDR files, perform image processing (gamma correction), and output a combined multipage TIFF for archival or further image analysis.
 */
