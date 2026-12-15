// HOW-TO: Combine Multiple TIFF Files into a Multi‑Frame TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath1 = "input1.tif";
            string inputPath2 = "input2.tif";
            string inputPath3 = "input3.tif";
            string outputPath = "output/combined.tif";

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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage tiff1 = (TiffImage)Image.Load(inputPath1))
            using (TiffImage tiff2 = (TiffImage)Image.Load(inputPath2))
            using (TiffImage tiff3 = (TiffImage)Image.Load(inputPath3))
            {
                TiffFrame firstFrame = tiff1.Frames[0];
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default)
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                using (TiffImage dest = (TiffImage)Image.Create(tiffOptions, firstFrame.Width, firstFrame.Height))
                {
                    ((RasterImage)dest.ActiveFrame).SavePixels(
                        dest.ActiveFrame.Bounds,
                        ((RasterImage)firstFrame).LoadPixels(firstFrame.Bounds));

                    var sources = new List<TiffImage> { tiff1, tiff2, tiff3 };
                    foreach (var src in sources)
                    {
                        foreach (TiffFrame frame in src.Frames)
                        {
                            if (src == tiff1 && frame == firstFrame)
                                continue;
                            dest.AddFrame(TiffFrame.CopyFrame(frame));
                        }
                    }

                    dest.Save();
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
 * 1. When you need to merge scanned pages stored as separate TIFF files into a single multi‑frame TIFF for easier distribution or printing.
 * 2. When a medical imaging application must combine individual DICOM‑exported TIFF slices into one file for archival compliance.
 * 3. When a document management system requires concatenating separate TIFF invoices into a single searchable TIFF document.
 * 4. When a GIS workflow needs to stitch together tiled TIFF raster layers into one multi‑page TIFF for batch analysis.
 * 5. When an automated reporting tool creates separate chart images in TIFF format and must bundle them into a single file for email attachment.
 */
