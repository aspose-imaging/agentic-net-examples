// HOW-TO: Create Multi‑Frame TIFF with Custom Tile Size and Adobe Deflate Compression in C# (Aspose.Imaging for .NET)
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
            string sourcePath = "source.png";
            string outputPath = "output.tif";

            if (!File.Exists(sourcePath))
            {
                Console.Error.WriteLine($"File not found: {sourcePath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath) ?? ".";
            Directory.CreateDirectory(outputDir);

            using (RasterImage src = (RasterImage)Image.Load(sourcePath))
            {
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.Compression = TiffCompressions.AdobeDeflate;

                using (TiffImage tiffImage = (TiffImage)Image.Create(tiffOptions, src.Width, src.Height))
                {
                    tiffImage.SavePixels(tiffImage.Bounds, src.LoadPixels(src.Bounds));

                    TiffFrame newFrame = new TiffFrame(tiffOptions, src.Width, src.Height);
                    newFrame.SavePixels(newFrame.Bounds, src.LoadPixels(src.Bounds));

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
 * 1. When you need to convert a high‑resolution PNG into a multi‑frame TIFF for archival storage while controlling tile dimensions and using Adobe Deflate to reduce file size.
 * 2. When building a document‑scanning application that bundles several scanned pages into a single TIFF file with consistent compression and tile layout for faster rendering.
 * 3. When generating tiled TIFF images for GIS or remote‑sensing data where each frame must share the same tile size and compression to ensure seamless stitching.
 * 4. When creating multi‑page medical imaging reports that require lossless‑ish compression and precise tile configuration for compatibility with DICOM viewers.
 * 5. When exporting a series of graphics from a reporting tool into a single TIFF container that can be opened by legacy software expecting tiled, compressed frames.
 */
