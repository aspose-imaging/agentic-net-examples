// HOW-TO: Convert DjVu Pages to PNG in Parallel Using C# (Aspose.Imaging for .NET)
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
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;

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

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                int pageCount = djvu.Pages.Length;
                var pageIndices = Enumerable.Range(0, pageCount).ToList();

                System.Threading.Tasks.Parallel.ForEach(pageIndices, pageIndex =>
                {
                    string outputPath = Path.Combine(outputDir, $"page_{pageIndex}.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    djvu.Pages[pageIndex].Save(outputPath, new PngOptions());
                });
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
 * 1. When a developer needs to extract each page of a multi‑page DjVu document and save them as individual PNG files for web preview or thumbnail generation.
 * 2. When an application must speed up bulk conversion of large DjVu archives by leveraging multithreading with Parallel.ForEach to reduce processing time.
 * 3. When integrating Aspose.Imaging into a .NET service that receives DjVu uploads and automatically creates PNG assets for downstream image analysis pipelines.
 * 4. When building a document management system that stores scanned books in DjVu format but requires PNG images for compatibility with browsers and mobile devices.
 * 5. When automating a nightly batch job that converts newly added DjVu files into PNG pages for archival backup and searchable image indexing.
 */
