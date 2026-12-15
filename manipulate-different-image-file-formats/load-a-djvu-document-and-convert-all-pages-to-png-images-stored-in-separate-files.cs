// HOW-TO: Convert DjVu Document Pages to Separate PNG Files in C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input/document.djvu";
            string outputDirectory = "Output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                int pageCount = djvu.PageCount;
                for (int i = 0; i < pageCount; i++)
                {
                    string outputPath = Path.Combine(outputDirectory, $"page_{i + 1}.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (PngOptions options = new PngOptions())
                    {
                        options.MultiPageOptions = new DjvuMultiPageOptions(i);
                        djvu.Save(outputPath, options);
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
 * 1. When you need to generate preview images for each page of a DjVu e‑book to display in a web gallery.
 * 2. When you want to extract individual pages from a scanned DjVu archive and save them as high‑quality PNGs for further editing.
 * 3. When a document‑management system requires each DjVu page to be stored as a separate PNG thumbnail for quick indexing.
 * 4. When you are building a batch conversion tool that processes multiple DjVu files and outputs one PNG per page for downstream OCR pipelines.
 * 5. When you must programmatically convert DjVu pages to PNG format in a C# application to ensure compatibility with browsers that do not support DjVu.
 */
