// HOW-TO: Batch Convert TIFF to WebP in Parallel with Memory Limit in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

            Directory.CreateDirectory(inputDirectory);
            Directory.CreateDirectory(outputDirectory);

            var tiffFiles = Directory.GetFiles(inputDirectory, "*.tif")
                .Concat(Directory.GetFiles(inputDirectory, "*.tiff"))
                .ToList();

            tiffFiles.AsParallel().ForAll(inputPath =>
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + ".webp");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                var loadOptions = new LoadOptions { BufferSizeHint = 50 };

                using (Image image = Image.Load(inputPath, loadOptions))
                {
                    var webpOptions = new WebPOptions();
                    image.Save(outputPath, webpOptions);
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
 * 1. When you need to quickly convert a large folder of high‑resolution TIFF scans to smaller WebP files for web delivery while keeping memory consumption low.
 * 2. When an automated image pipeline must process multiple TIFF assets concurrently on a server using Aspose.Imaging to meet performance targets.
 * 3. When you want to replace legacy TIFF images with modern WebP format in a desktop application without loading the entire image into memory.
 * 4. When a batch job has to respect limited RAM on a cloud VM and still export thousands of TIFF files to WebP using parallel threads.
 * 5. When you are building a migration tool that reads TIFF files from a directory, applies Aspose’s LoadOptions buffer hint, and saves them as WebP for faster loading in browsers.
 */
