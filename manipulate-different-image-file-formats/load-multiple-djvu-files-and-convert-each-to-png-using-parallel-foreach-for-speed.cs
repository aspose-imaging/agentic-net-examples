// HOW-TO: Batch Convert DjVu Files to PNG with Parallel Processing in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.djvu");

            System.Threading.Tasks.Parallel.ForEach(files, inputPath =>
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
                {
                    for (int i = 0; i < djvu.Pages.Length; i++)
                    {
                        string fileName = Path.GetFileNameWithoutExtension(inputPath);
                        string outputPath = Path.Combine(outputDirectory, $"{fileName}_page{i + 1}.png");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        using (PngOptions pngOptions = new PngOptions())
                        {
                            djvu.Pages[i].Save(outputPath, pngOptions);
                        }
                    }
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
 * 1. When you need to quickly generate PNG previews of every page in a large collection of DjVu documents for a web gallery.
 * 2. When an archival system must convert scanned DjVu books into PNG images for OCR processing while reducing conversion time with parallel execution.
 * 3. When a desktop application has to batch‑export DjVu pages to PNG for printing or further editing, utilizing multiple CPU cores for speed.
 * 4. When a server‑side service receives multiple DjVu uploads and must transform each page to PNG thumbnails efficiently using Parallel.ForEach.
 * 5. When a migration project requires converting legacy DjVu files to PNG format in bulk without blocking the main thread.
 */
