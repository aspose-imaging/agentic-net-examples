// HOW-TO: Convert CMX To Multi‑Page TIFF With Blank Pages In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Cmx;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.cmx";
            string outputPath = "output/multi_page.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CmxImage cmx = (CmxImage)Image.Load(inputPath))
            {
                int width = cmx.Width;
                int height = cmx.Height;

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                using (TiffImage tiff = (TiffImage)Image.Create(tiffOptions, width, height))
                {
                    // Rasterize CMX to PNG in memory and copy to first TIFF frame
                    using (MemoryStream ms = new MemoryStream())
                    {
                        PngOptions pngOptions = new PngOptions { Source = new StreamSource(ms) };
                        cmx.Save(ms, pngOptions);
                        ms.Position = 0;
                        using (RasterImage raster = (RasterImage)Image.Load(ms))
                        {
                            var pixels = raster.LoadPixels(raster.Bounds);
                            tiff.ActiveFrame = tiff.Frames[0];
                            tiff.ActiveFrame.SavePixels(tiff.ActiveFrame.Bounds, pixels);
                        }
                    }

                    // Add blank pages
                    int blankPages = 2;
                    for (int i = 0; i < blankPages; i++)
                    {
                        tiff.AddFrame(new TiffFrame(tiffOptions, width, height));
                    }

                    tiff.Save(outputPath);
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
 * 1. When you need to archive a single‑page CMX design as a multi‑page TIFF document and insert placeholder pages for later content.
 * 2. When a printing workflow requires a TIFF file with a specific page count, adding blank pages after converting a CMX source.
 * 3. When integrating legacy CMX drawings into a document management system that only accepts multi‑page TIFF files.
 * 4. When generating a TIFF report that combines a rasterized CMX image with additional empty pages for signatures or notes.
 * 5. When automating batch conversion of CMX files to TIFF and need to ensure each output has a consistent number of pages for downstream processing.
 */
