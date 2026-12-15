// HOW-TO: Apply Gaussian Blur to Multiple CDR Files and Merge into Multipage TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cdr;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input CDR file paths
            string[] cdrPaths = { "input1.cdr", "input2.cdr", "input3.cdr" };
            // Hardcoded output TIFF path
            string outputPath = "output/merged.tif";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Validate input files
            foreach (string path in cdrPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
            }

            // Process first CDR to create the TIFF canvas
            string firstCdrPath = cdrPaths[0];
            using (CdrImage firstCdr = (CdrImage)Image.Load(firstCdrPath))
            using (MemoryStream firstMs = new MemoryStream())
            {
                firstCdr.Save(firstMs, new PngOptions());
                firstMs.Position = 0;
                using (RasterImage firstRaster = (RasterImage)Image.Load(firstMs))
                {
                    // Apply Gaussian blur
                    firstRaster.Filter(firstRaster.Bounds,
                        new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0));

                    // Prepare TIFF options
                    TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);

                    // Create TIFF image with dimensions of the first raster
                    using (TiffImage tiffImage = (TiffImage)Image.Create(tiffOptions, firstRaster.Width, firstRaster.Height))
                    {
                        // Save first page pixels
                        tiffImage.SavePixels(tiffImage.Bounds, firstRaster.LoadPixels(firstRaster.Bounds));

                        // Process remaining CDR files
                        for (int i = 1; i < cdrPaths.Length; i++)
                        {
                            string cdrPath = cdrPaths[i];
                            using (CdrImage cdr = (CdrImage)Image.Load(cdrPath))
                            using (MemoryStream ms = new MemoryStream())
                            {
                                cdr.Save(ms, new PngOptions());
                                ms.Position = 0;
                                using (RasterImage raster = (RasterImage)Image.Load(ms))
                                {
                                    // Apply Gaussian blur
                                    raster.Filter(raster.Bounds,
                                        new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0));

                                    // Create a new frame and copy pixels
                                    TiffFrame frame = new TiffFrame(tiffOptions, raster.Width, raster.Height);
                                    frame.SavePixels(frame.Bounds, raster.LoadPixels(raster.Bounds));
                                    tiffImage.AddFrame(frame);
                                }
                            }
                        }

                        // Save the multipage TIFF
                        tiffImage.Save(outputPath, tiffOptions);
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
 * 1. When you need to batch‑process CorelDRAW (CDR) artwork, apply a soft Gaussian blur to each page and combine them into a single multipage TIFF for printing or archival.
 * 2. When creating a preview catalog of design drafts, you can blur sensitive details in multiple CDR files before merging them into one TIFF document.
 * 3. When automating a workflow that converts vector CDR drawings into raster images with a uniform blur effect and stores them as a compressed LZW‑encoded TIFF stack.
 * 4. When generating a slideshow of blurred background images from several CDR sources, merging them into a multipage TIFF simplifies loading in presentation software.
 * 5. When preparing a set of blurred CDR pages for a web service that expects a single TIFF file, this code consolidates the processed pages into the required format.
 */
