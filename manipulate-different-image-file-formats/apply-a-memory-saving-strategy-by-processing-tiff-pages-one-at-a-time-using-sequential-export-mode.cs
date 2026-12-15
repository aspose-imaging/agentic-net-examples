// HOW-TO: Rotate Each Page of a Multipage TIFF Sequentially in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input/multipage.tif";
            string outputPath = "output/processed.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (TiffImage tiff = (TiffImage)Image.Load(inputPath))
            {
                tiff.PageExportingAction = (index, page) =>
                {
                    if (page is RasterImage raster)
                    {
                        raster.Rotate(90);
                    }
                };

                TiffOptions options = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);
                options.Compression = TiffCompressions.Lzw;

                tiff.Save(outputPath, options);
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
 * 1. When you need to rotate every page of a large multipage TIFF without loading the whole file into memory.
 * 2. When you want to apply a 90‑degree rotation to each raster page of a scanned document batch while keeping the file size small with LZW compression.
 * 3. When processing high‑resolution TIFF archives on a server with limited RAM, using Aspose.Imaging’s sequential export mode to handle pages one at a time.
 * 4. When converting a multi‑page TIFF into a new LZW‑compressed TIFF after applying page‑level transformations such as rotation.
 * 5. When automating a workflow that extracts, modifies, and re‑saves each page of a multipage TIFF in a .NET application while preserving image quality.
 */
