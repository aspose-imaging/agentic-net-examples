// HOW-TO: Convert DjVu Pages 5 to 10 to TIFF Using Parallel C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.djvu";
            string outputDir = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            int startPage = 5;
            int endPage = 10;
            var pageIndices = Enumerable.Range(startPage, endPage - startPage + 1).ToList();

            System.Threading.Tasks.Parallel.ForEach(pageIndices, pageIndex =>
            {
                using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
                {
                    string outPath = Path.Combine(outputDir, $"page_{pageIndex}.tif");
                    TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);
                    tiffOptions.MultiPageOptions = new DjvuMultiPageOptions(pageIndex);
                    djvu.Save(outPath, tiffOptions);
                }
            });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to extract a specific range of pages from a large DjVu document and save them as compressed TIFF files for archival or printing.
 * 2. When you want to speed up the conversion of multiple DjVu pages by processing them concurrently on multi‑core CPUs.
 * 3. When integrating document workflows that require converting scanned DjVu files into TIFF format for compatibility with legacy imaging systems.
 * 4. When building a batch‑processing tool that automatically creates separate TIFF images for selected pages of a DjVu ebook.
 * 5. When developing a server‑side service that generates TIFF thumbnails of DjVu pages on demand for web viewers.
 */
