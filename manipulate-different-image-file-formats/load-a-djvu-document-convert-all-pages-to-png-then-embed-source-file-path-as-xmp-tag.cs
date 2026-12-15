// HOW-TO: Convert Each Page of a DjVu File to PNG with Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.djvu");
            string outputDirectory = Path.Combine("Output");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                int pageCount = djvu.Pages.Length;
                for (int i = 0; i < pageCount; i++)
                {
                    string outputPath = Path.Combine(outputDirectory, $"page_{i + 1}.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    var multiPageOptions = new DjvuMultiPageOptions(i);
                    var pngOptions = new PngOptions
                    {
                        Source = new FileCreateSource(outputPath, false),
                        MultiPageOptions = multiPageOptions
                    };

                    djvu.Save(outputPath, pngOptions);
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
 * 1. When you need to extract individual pages from a multi‑page DjVu document and save them as high‑quality PNG files for web display or further processing.
 * 2. When a document management system must convert archived DjVu scans into PNG thumbnails for preview generation.
 * 3. When an automated batch job has to transform a collection of DjVu files into separate PNG images for OCR or image analysis pipelines.
 * 4. When you want to preserve the original page layout while converting DjVu pages to PNG for inclusion in a PDF or PowerPoint presentation.
 * 5. When a legacy application only supports PNG input, requiring conversion of DjVu source files page by page using C# and Aspose.Imaging.
 */
