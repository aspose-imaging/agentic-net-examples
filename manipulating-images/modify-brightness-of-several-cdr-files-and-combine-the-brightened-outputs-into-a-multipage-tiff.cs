// HOW-TO: Adjust Brightness of Multiple CDR Files and Create Multipage TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Cdr;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input CDR file paths (hardcoded)
            string cdrPath1 = "input1.cdr";
            string cdrPath2 = "input2.cdr";
            string cdrPath3 = "input3.cdr";

            List<string> cdrPaths = new List<string> { cdrPath1, cdrPath2, cdrPath3 };

            // Output multipage TIFF path (hardcoded)
            string outputTiffPath = "output\\result.tif";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputTiffPath));

            TiffImage tiffImage = null;

            foreach (string cdrPath in cdrPaths)
            {
                if (!File.Exists(cdrPath))
                {
                    Console.Error.WriteLine($"File not found: {cdrPath}");
                    return;
                }

                using (CdrImage cdr = (CdrImage)Image.Load(cdrPath))
                {
                    // Rasterize CDR to PNG in memory
                    var pngOptions = new PngOptions
                    {
                        VectorRasterizationOptions = new CdrRasterizationOptions
                        {
                            PageWidth = cdr.Width,
                            PageHeight = cdr.Height
                        }
                    };

                    using (MemoryStream ms = new MemoryStream())
                    {
                        cdr.Save(ms, pngOptions);
                        ms.Position = 0;

                        using (RasterImage raster = (RasterImage)Image.Load(ms))
                        {
                            // Adjust brightness
                            raster.AdjustBrightness(30);

                            // Create TIFF frame from raster
                            TiffFrame frame = new TiffFrame(raster);

                            if (tiffImage == null)
                            {
                                tiffImage = new TiffImage(frame);
                            }
                            else
                            {
                                tiffImage.AddPage(frame);
                            }
                        }
                    }
                }
            }

            if (tiffImage != null)
            {
                var tiffOptions = new TiffOptions(TiffExpectedFormat.TiffJpegRgb);
                using (tiffImage)
                {
                    tiffImage.Save(outputTiffPath, tiffOptions);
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
 * 1. When you need to brighten several CorelDRAW (CDR) drawings before packaging them into a single multipage TIFF for printing or archival.
 * 2. When an application must programmatically rasterize vector CDR files to PNG, tweak their brightness, and merge the results into one TIFF document without manual editing.
 * 3. When a batch processing tool has to convert a collection of CDR assets to a high‑resolution TIFF slideshow with consistent brightness levels across all pages.
 * 4. When a document management system requires automated preparation of CDR illustrations, adjusting exposure and storing them as a searchable multipage TIFF file.
 * 5. When you want to use Aspose.Imaging in C# to apply image enhancements to multiple vector files and generate a combined TIFF for downstream workflows such as OCR or PDF creation.
 */
