// HOW-TO: Adjust Contrast Of Multiple CDR Files And Merge Into Multipage TIFF In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Cdr;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input and output paths
            string input1 = "input1.cdr";
            string input2 = "input2.cdr";
            string input3 = "input3.cdr";
            string outputPath = "output\\merged.tif";

            // Validate input files
            if (!File.Exists(input1)) { Console.Error.WriteLine($"File not found: {input1}"); return; }
            if (!File.Exists(input2)) { Console.Error.WriteLine($"File not found: {input2}"); return; }
            if (!File.Exists(input3)) { Console.Error.WriteLine($"File not found: {input3}"); return; }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // List to hold processed raster images
            List<RasterImage> rasters = new List<RasterImage>();

            // Process each CDR file: rasterize, adjust contrast, store raster
            foreach (var cdrPath in new[] { input1, input2, input3 })
            {
                using (var cdr = (CdrImage)Image.Load(cdrPath))
                {
                    using (var ms = new MemoryStream())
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
                        var raster = (RasterImage)Image.Load(ms);
                        raster.AdjustContrast(20f);
                        rasters.Add(raster);
                    }
                }
            }

            // Create multipage TIFF and add frames
            TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);
            var firstRaster = rasters[0];
            using (var tiff = (TiffImage)Image.Create(tiffOptions, firstRaster.Width, firstRaster.Height))
            {
                // First frame
                tiff.ActiveFrame.SavePixels(tiff.ActiveFrame.Bounds, firstRaster.LoadPixels(firstRaster.Bounds));

                // Additional frames
                for (int i = 1; i < rasters.Count; i++)
                {
                    var raster = rasters[i];
                    var frame = new TiffFrame(tiffOptions, raster.Width, raster.Height);
                    tiff.AddFrame(frame);
                    tiff.Frames[i].SavePixels(tiff.Frames[i].Bounds, raster.LoadPixels(raster.Bounds));
                }

                // Save the multipage TIFF
                tiff.Save(outputPath);
            }

            // Dispose raster images
            foreach (var raster in rasters)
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
 * 1. When a developer needs to programmatically lower or raise the contrast of several CorelDRAW (CDR) drawings before creating a single multi‑page TIFF for printing or archival.
 * 2. When an application must convert vector CDR artwork to raster images, apply image‑enhancement filters, and bundle the results into one TIFF file for downstream processing.
 * 3. When a batch workflow requires automated processing of multiple CDR files, adjusting visual quality and delivering a combined TIFF that can be opened by standard image viewers.
 * 4. When a document management system stores designs as CDR and needs to generate a searchable, multi‑page TIFF preview with consistent contrast across all pages.
 * 5. When a developer wants to integrate Aspose.Imaging into a C# service that rasterizes CDR pages, modifies their contrast, and merges them into a single TIFF for email attachment or web display.
 */
