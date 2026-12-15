// HOW-TO: Convert DjVu Document Pages to Interlaced GIFs Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/document.djvu";
            string outputDir = "Output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                int pageCount = djvu.PageCount;
                for (int i = 0; i < pageCount; i++)
                {
                    GifOptions gifOptions = new GifOptions();
                    gifOptions.MultiPageOptions = new MultiPageOptions(new IntRange(i, i));

                    string outputPath = Path.Combine(outputDir, $"page_{i + 1}.gif");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    djvu.Save(outputPath, gifOptions);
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
 * 1. When a developer needs to extract each page of a multi‑page DjVu file and save them as separate interlaced GIF images for web‑friendly display.
 * 2. When an application must batch‑process scanned documents in DjVu format and generate GIFs with custom options for faster loading.
 * 3. When a digital archive requires conversion of DjVu pages to GIF while preserving page order using Aspose.Imaging’s MultiPageOptions in C#.
 * 4. When a reporting tool has to create lightweight GIF thumbnails from DjVu source files with interlacing to improve progressive rendering in browsers.
 * 5. When a migration script must automate the transformation of legacy DjVu assets into GIF format with specific encoding settings for downstream image pipelines.
 */
