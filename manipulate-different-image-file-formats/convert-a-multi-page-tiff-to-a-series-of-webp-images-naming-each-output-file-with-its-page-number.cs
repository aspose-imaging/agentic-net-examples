// HOW-TO: Convert Multi‑Page TIFF to Separate WebP Files with Page Numbers in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tif";
            string outputDir = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            using (TiffImage tiff = (TiffImage)Image.Load(inputPath))
            {
                int pageCount = tiff.Frames.Count();
                for (int i = 0; i < pageCount; i++)
                {
                    tiff.ActiveFrame = tiff.Frames[i];
                    int width = tiff.ActiveFrame.Width;
                    int height = tiff.ActiveFrame.Height;
                    Color[] pixels = tiff.ActiveFrame.LoadPixels(tiff.ActiveFrame.Bounds);

                    string outputPath = Path.Combine(outputDir, $"page_{i + 1}.webp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    WebPOptions options = new WebPOptions();
                    options.Source = new FileCreateSource(outputPath, false);
                    using (Image webp = Image.Create(options, width, height))
                    {
                        ((RasterImage)webp).SavePixels(((RasterImage)webp).Bounds, pixels);
                        webp.Save();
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
 * 1. When you need to extract each page of a scanned multi‑page document and serve them as lightweight WebP images for faster web loading.
 * 2. When an application must convert archival TIFF files into individual WebP thumbnails while preserving the original page order.
 * 3. When a batch process has to generate page‑specific WebP assets from a multi‑page TIFF to feed into a PDF‑to‑HTML conversion pipeline.
 * 4. When you want to create separate WebP images from a multi‑page TIFF and store them in cloud storage with predictable filenames.
 * 5. When a reporting tool requires each page of a multi‑page TIFF chart to be saved as a WebP image for inclusion in responsive email templates.
 */
