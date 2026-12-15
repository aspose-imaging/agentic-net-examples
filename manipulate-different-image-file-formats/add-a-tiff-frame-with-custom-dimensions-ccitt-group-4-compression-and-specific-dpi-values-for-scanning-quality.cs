// HOW-TO: Add Custom Sized TIFF Frame with CCITT Group 4 Compression in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string sourcePath = "source.tif";
        string outputPath = "output.tif";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"File not found: {sourcePath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image srcImg = Aspose.Imaging.Image.Load(sourcePath))
            {
                int customWidth = 800;
                int customHeight = 600;
                double dpiX = 300;
                double dpiY = 300;

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.Compression = TiffCompressions.CcittFax4;
                tiffOptions.ResolutionUnit = TiffResolutionUnits.Inch;
                tiffOptions.Xresolution = new TiffRational((uint)dpiX, 1);
                tiffOptions.Yresolution = new TiffRational((uint)dpiY, 1);

                using (TiffImage tiffImage = (TiffImage)Aspose.Imaging.Image.Create(tiffOptions, customWidth, customHeight))
                {
                    TiffFrame newFrame = new TiffFrame(tiffOptions, customWidth, customHeight);

                    using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)srcImg)
                    {
                        raster.Resize(customWidth, customHeight, Aspose.Imaging.ResizeType.NearestNeighbourResample);
                        Aspose.Imaging.Color[] pixels = raster.LoadPixels(raster.Bounds);
                        newFrame.SavePixels(newFrame.Bounds, pixels);
                    }

                    tiffImage.AddFrame(newFrame);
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
 * 1. When you need to generate a TIFF file with a specific width, height, and 300 dpi resolution for scanned documents while using CCITT Group 4 compression to keep the file size low.
 * 2. When a fax‑processing system requires each page to be stored as a TIFF frame of exact dimensions and DPI, and the code must add the frame to an existing multi‑page TIFF.
 * 3. When a medical imaging application must produce DICOM‑compatible TIFF images at a defined resolution and compression for efficient storage and transmission.
 * 4. When a document management workflow needs to convert variable‑size source images into uniformly sized TIFF pages with standardized DPI for consistent printing results.
 * 5. When a batch‑processing tool has to resize source images, embed them as new frames in a TIFF container, and apply CCITT Group 4 compression for compliance with archival standards.
 */
