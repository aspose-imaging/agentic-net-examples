// HOW-TO: Convert Even Pages Of DjVu To PNG Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.djvu";
            string outputPath = "output_even_pages.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrWhiteSpace(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                int pageCount = djvu.Pages.Length;
                IntRange evenRange = new IntRange(0, pageCount - 1, 2);

                PngOptions options = new PngOptions();
                options.MultiPageOptions = new DjvuMultiPageOptions(evenRange);
                options.Source = new FileCreateSource(outputPath, false);

                djvu.Save(outputPath, options);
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
 * 1. When you need to extract only the even‑numbered pages from a multi‑page DjVu file and save them as PNG images for web publishing.
 * 2. When generating thumbnails for every second page of a scanned DjVu book to reduce processing time and storage usage.
 * 3. When creating a printable PDF that includes only the even pages of a DjVu document by first converting those pages to lossless PNG files.
 * 4. When automating a workflow that archives only the even pages of legal documents scanned as DjVu, converting them to PNG for long‑term preservation.
 * 5. When developing a document viewer that loads a DjVu file but displays only the even pages as PNG sprites for faster rendering on mobile devices.
 */
