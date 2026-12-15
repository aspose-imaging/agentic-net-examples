// HOW-TO: Crop Each DjVu Page And Save As BMP Using C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.djvu";
        string outputDir = "Output";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            using (DjvuImage djvu = (DjvuImage)Aspose.Imaging.Image.Load(inputPath))
            {
                for (int i = 0; i < djvu.Pages.Length; i++)
                {
                    var page = (DjvuPage)djvu.Pages[i];
                    using (Aspose.Imaging.RasterImage raster = page.GetBackgroundImage())
                    {
                        if (!raster.IsCached)
                        {
                            raster.CacheData();
                        }

                        Aspose.Imaging.Rectangle cropRect = new Aspose.Imaging.Rectangle(10, 10, 200, 200);
                        raster.Crop(cropRect);

                        string outputPath = Path.Combine(outputDir, $"page_{i + 1}.bmp");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        BmpOptions bmpOptions = new BmpOptions();
                        raster.Save(outputPath, bmpOptions);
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
 * 1. When you need to extract a specific region from every page of a multi‑page DjVu file and store the results as BMP images for further processing or archival.
 * 2. When a document‑scanning workflow requires converting scanned DjVu pages to a raster format while discarding margins or borders by cropping.
 * 3. When a legacy application only supports BMP files and you must programmatically transform DjVu pages into BMP after trimming unwanted edges.
 * 4. When generating thumbnails or preview images from a DjVu e‑book, and you want each thumbnail to be a cropped BMP of a defined size.
 * 5. When performing batch image analysis on DjVu content and need each page pre‑cropped and saved as BMP to feed into a computer‑vision library.
 */
