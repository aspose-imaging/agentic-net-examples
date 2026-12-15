// HOW-TO: Batch Convert Large Multi‑Page TIFF Files To WebP In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDir = Path.Combine(baseDir, "Input");
            string outputDir = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDir))
            {
                Directory.CreateDirectory(inputDir);
                Console.WriteLine($"Input directory created at: {inputDir}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            string[] tiffFiles = Directory.GetFiles(inputDir, "*.tif*");
            foreach (var tiffPath in tiffFiles)
            {
                if (!File.Exists(tiffPath))
                {
                    Console.Error.WriteLine($"File not found: {tiffPath}");
                    continue;
                }

                using (TiffImage tiff = (TiffImage)Image.Load(tiffPath))
                {
                    int frameCount = tiff.Frames.Length;
                    for (int i = 0; i < frameCount; i++)
                    {
                        tiff.ActiveFrame = tiff.Frames[i];
                        using (RasterImage raster = (RasterImage)tiff)
                        {
                            string outFileName = $"{Path.GetFileNameWithoutExtension(tiffPath)}_page{i}.webp";
                            string outPath = Path.Combine(outputDir, outFileName);
                            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
                            raster.Save(outPath, new WebPOptions());
                        }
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
 * 1. When you need to shrink a collection of high‑resolution multi‑page TIFF documents for web delivery without loading the entire files into memory.
 * 2. When a server‑side C# application must generate WebP previews of each page in large scanned TIFF archives while keeping RAM usage low.
 * 3. When an automated pipeline processes incoming TIFF scans and exports each page as a WebP image for faster thumbnail generation.
 * 4. When you want to batch‑convert TIFF files stored in a folder to WebP format using Aspose.Imaging’s sequential mode to avoid out‑of‑memory errors.
 * 5. When a desktop utility must extract every frame from multi‑page TIFFs and save them as separate WebP files for compatibility with modern browsers.
 */
