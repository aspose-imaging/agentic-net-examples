// HOW-TO: Batch Convert BMP Files to PNG Using Parallel Processing in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = @"C:\InputBmp";
            string outputFolder = @"C:\OutputPng";

            string[] bmpFiles = Directory.GetFiles(inputFolder, "*.bmp", SearchOption.TopDirectoryOnly);

            Parallel.ForEach(bmpFiles, bmpPath =>
            {
                string inputPath = bmpPath;
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var pngOptions = new PngOptions();
                    image.Save(outputPath, pngOptions);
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
 * 1. When you need to migrate a large collection of legacy BMP assets to web‑friendly PNG format while preserving original filenames.
 * 2. When you want to reduce storage size and improve loading speed of images in a mobile app by converting BMP screenshots to PNG in bulk.
 * 3. When you are preparing scanned BMP diagrams for OCR or PDF generation and require fast multithreaded conversion to lossless PNG.
 * 4. When an automated build or CI pipeline must transform BMP resources into PNG for cross‑platform deployment without manual intervention.
 * 5. When a desktop utility must process user‑uploaded BMP files and output PNG thumbnails quickly using Aspose.Imaging’s parallel execution.
 */
