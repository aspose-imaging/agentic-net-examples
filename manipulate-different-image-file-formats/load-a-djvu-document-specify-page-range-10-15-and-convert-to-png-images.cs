// HOW-TO: Convert DjVu Pages 10 to 15 to PNG Images in C# (Aspose.Imaging for .NET)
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
                int startPage = 10;
                int endPage = 15;

                if (startPage < 0) startPage = 0;
                if (endPage >= djvu.Pages.Length) endPage = djvu.Pages.Length - 1;

                for (int i = startPage; i <= endPage; i++)
                {
                    string outputPath = Path.Combine(outputDir, $"page_{i}.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    PngOptions options = new PngOptions
                    {
                        MultiPageOptions = new DjvuMultiPageOptions(i)
                    };

                    djvu.Save(outputPath, options);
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
 * 1. When you need to extract a specific range of pages from a DjVu document and save each page as a separate PNG file for web preview.
 * 2. When you are building a document conversion service that must generate high‑quality PNG thumbnails for selected DjVu pages.
 * 3. When you want to automate the creation of printable PNG images from a multi‑page DjVu file for archival or reporting purposes.
 * 4. When a desktop application requires converting only certain DjVu pages (e.g., pages 10‑15) to PNG to reduce processing time and memory usage.
 * 5. When you need to batch‑process DjVu files and export a defined page interval as PNG images for integration with other image‑processing pipelines.
 */
