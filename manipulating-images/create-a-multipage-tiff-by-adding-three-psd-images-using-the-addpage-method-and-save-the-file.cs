// HOW-TO: Create Multipage TIFF From PSD Images Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath1 = "psd1.psd";
            string inputPath2 = "psd2.psd";
            string inputPath3 = "psd3.psd";
            string outputPath = "output\\multipage.tif";

            // Validate input files
            if (!File.Exists(inputPath1))
            {
                Console.Error.WriteLine($"File not found: {inputPath1}");
                return;
            }
            if (!File.Exists(inputPath2))
            {
                Console.Error.WriteLine($"File not found: {inputPath2}");
                return;
            }
            if (!File.Exists(inputPath3))
            {
                Console.Error.WriteLine($"File not found: {inputPath3}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load PSD images
            using (Image psdImage1 = Image.Load(inputPath1))
            using (Image psdImage2 = Image.Load(inputPath2))
            using (Image psdImage3 = Image.Load(inputPath3))
            {
                // Cast to RasterImage to access pixel data
                RasterImage raster1 = (RasterImage)psdImage1;
                RasterImage raster2 = (RasterImage)psdImage2;
                RasterImage raster3 = (RasterImage)psdImage3;

                int width = raster1.Width;
                int height = raster1.Height;

                // Create TiffOptions
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);

                // Create a blank multipage TIFF with the size of the first image
                using (TiffImage tiffImage = (TiffImage)Image.Create(tiffOptions, width, height))
                {
                    // Copy pixels of the first PSD into the first page
                    Color[] pixels1 = raster1.LoadPixels(raster1.Bounds);
                    tiffImage.SavePixels(tiffImage.Bounds, pixels1);

                    // Add second page
                    TiffFrame frame2 = new TiffFrame(tiffOptions, width, height);
                    Color[] pixels2 = raster2.LoadPixels(raster2.Bounds);
                    frame2.SavePixels(frame2.Bounds, pixels2);
                    tiffImage.AddFrame(frame2);

                    // Add third page
                    TiffFrame frame3 = new TiffFrame(tiffOptions, width, height);
                    Color[] pixels3 = raster3.LoadPixels(raster3.Bounds);
                    frame3.SavePixels(frame3.Bounds, pixels3);
                    tiffImage.AddFrame(frame3);

                    // Save the multipage TIFF
                    tiffImage.Save(outputPath);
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
 * 1. When you need to combine several layered Photoshop (PSD) files into a single multi‑page TIFF for archival or printing workflows.
 * 2. When a document management system requires a multi‑page TIFF that contains each page as a separate image extracted from PSD sources.
 * 3. When generating a PDF‑like bundle where each PSD represents a page and the target format must be a TIFF that supports multiple pages.
 * 4. When automating batch conversion of design assets to a single TIFF file to reduce file handling overhead in C# applications.
 * 5. When integrating with legacy imaging software that only reads multi‑page TIFFs, and you must programmatically assemble the pages from existing PSD files.
 */
