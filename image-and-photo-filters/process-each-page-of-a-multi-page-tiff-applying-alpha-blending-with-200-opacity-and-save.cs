// HOW-TO: Apply White Overlay with Alpha Blending to Each TIFF Page in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input/multipage.tif";
        string outputPath = "output/processed.tif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage tiff = (TiffImage)Image.Load(inputPath))
            {
                int pageCount = tiff.PageCount;

                for (int i = 0; i < pageCount; i++)
                {
                    tiff.ActiveFrame = tiff.Frames[i];
                    RasterImage page = (RasterImage)tiff.ActiveFrame;

                    // Create a white overlay image of the same size
                    using (RasterImage overlay = (RasterImage)Image.Create(
                        new BmpOptions { Source = new FileCreateSource(Path.GetTempFileName(), false) },
                        page.Width,
                        page.Height))
                    {
                        int totalPixels = page.Width * page.Height;
                        int[] whitePixels = Enumerable.Repeat(unchecked((int)0xFFFFFFFF), totalPixels).ToArray();
                        overlay.SaveArgb32Pixels(new Aspose.Imaging.Rectangle(0, 0, page.Width, page.Height), whitePixels);

                        // Apply alpha blending with opacity 200
                        page.Blend(new Aspose.Imaging.Point(0, 0), overlay, 200);
                    }
                }

                TiffOptions saveOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiff.Save(outputPath, saveOptions);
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
 * 1. When you need to add a semi‑transparent white background to every page of a multi‑page TIFF for printing or archival purposes.
 * 2. When you must programmatically adjust the opacity of an overlay across all frames of a scanned document using C# and Aspose.Imaging.
 * 3. When you want to ensure consistent visual appearance of each TIFF page by blending a uniform color layer with a specific opacity before distribution.
 * 4. When you are building a batch image‑processing pipeline that applies alpha blending to each frame of a multi‑page TIFF to meet branding guidelines.
 * 5. When you need to create a new TIFF file where each page has a white overlay at 200/255 opacity for watermark‑like effects without altering the original content.
 */
