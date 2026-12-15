// HOW-TO: Convert Multi‑Page DjVu To Separate PNG Files In C# (Aspose.Imaging for .NET)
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
        string inputPath = "Input/sample.djvu";
        string outputDirectory = "Output";

        try
        {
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
 * 1. When you need to extract each page of a scanned DjVu document and save them as individual PNG images for web preview.
 * 2. When you want to automate batch conversion of DjVu archives into high‑resolution PNG files in a .NET backend service.
 * 3. When a digital library requires converting DjVu e‑books into PNG thumbnails for catalog display.
 * 4. When an image processing pipeline must read a DjVu file, split its pages, and store them as lossless PNGs for further analysis.
 * 5. When integrating Aspose.Imaging into a C# application to programmatically generate PNG assets from multi‑page DjVu sources for mobile apps.
 */
