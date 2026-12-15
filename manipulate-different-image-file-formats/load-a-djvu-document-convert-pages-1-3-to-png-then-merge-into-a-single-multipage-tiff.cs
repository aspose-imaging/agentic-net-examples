// HOW-TO: Convert DjVu Pages 1‑3 To PNG And Combine Into Multipage TIFF In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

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

            // Export pages 1-3 to PNG
            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                for (int i = 0; i < 3; i++)
                {
                    string pngPath = Path.Combine(outputDir, $"page{i + 1}.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(pngPath));
                    var pngOptions = new PngOptions
                    {
                        MultiPageOptions = new DjvuMultiPageOptions(i)
                    };
                    djvu.Save(pngPath, pngOptions);
                }
            }

            // Load PNGs
            var pngPaths = new[]
            {
                Path.Combine(outputDir, "page1.png"),
                Path.Combine(outputDir, "page2.png"),
                Path.Combine(outputDir, "page3.png")
            };

            var images = new List<Image>();
            foreach (var pngPath in pngPaths)
            {
                if (!File.Exists(pngPath))
                {
                    Console.Error.WriteLine($"File not found: {pngPath}");
                    return;
                }
                images.Add(Image.Load(pngPath));
            }

            // Merge into multipage TIFF
            string tiffPath = Path.Combine(outputDir, "merged.tif");
            Directory.CreateDirectory(Path.GetDirectoryName(tiffPath));
            using (Image result = Image.Create(images.ToArray(), true))
            {
                var tiffOptions = new TiffOptions(TiffExpectedFormat.TiffJpegRgb);
                result.Save(tiffPath, tiffOptions);
            }

            // Dispose loaded PNG images
            foreach (var img in images)
            {
                img.Dispose();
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
 * 1. When you need to extract specific pages from a DjVu document and save them as high‑quality PNG images for web preview or further editing.
 * 2. When you must create a single multipage TIFF file from selected DjVu pages to archive them in a format supported by many document management systems.
 * 3. When you are building a batch conversion tool that processes DjVu files, converts certain pages to PNG, and then bundles them into a TIFF for printing workflows.
 * 4. When you want to automate the preparation of DjVu content for OCR pipelines that require PNG input and a final TIFF output for downstream processing.
 * 5. When you need to programmatically generate a PDF‑compatible image sequence by first converting DjVu pages to PNG and then merging them into a multipage TIFF for inclusion in PDF documents.
 */
