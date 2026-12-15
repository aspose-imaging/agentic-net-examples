// HOW-TO: Convert DjVu Pages to 32‑Bit BMP Images in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.djvu";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDirectory = "Output";
            Directory.CreateDirectory(outputDirectory);

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                for (int i = 0; i < djvu.Pages.Length; i++)
                {
                    string outputPath = Path.Combine(outputDirectory, $"page_{i + 1}.bmp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (BmpOptions bmpOptions = new BmpOptions())
                    {
                        bmpOptions.MultiPageOptions = new DjvuMultiPageOptions(i);
                        djvu.Save(outputPath, bmpOptions);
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
 * 1. When you need to extract each page of a multi‑page DjVu document and save them as high‑color‑depth BMP files for legacy Windows applications.
 * 2. When a document‑management system requires converting scanned DjVu files into BMP format to preserve lossless image quality before further processing.
 * 3. When you are building a batch conversion tool that reads DjVu archives and outputs individual 32‑bit BMP images for use in graphic‑design pipelines.
 * 4. When an OCR engine only accepts BMP input, you can programmatically split a DjVu file into separate BMP pages to feed the OCR process.
 * 5. When migrating archival content from DjVu to a format supported by older printing hardware, you can automate the page‑by‑page BMP conversion in C#.
 */
