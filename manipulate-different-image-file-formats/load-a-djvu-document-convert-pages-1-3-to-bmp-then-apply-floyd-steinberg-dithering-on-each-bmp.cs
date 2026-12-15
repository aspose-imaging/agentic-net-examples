// HOW-TO: Convert First Three Pages of DjVu to BMP in C# (Aspose.Imaging for .NET)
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
            string outputDir = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                int pagesToConvert = Math.Min(3, djvu.Pages.Length);
                for (int i = 0; i < pagesToConvert; i++)
                {
                    string outputPath = Path.Combine(outputDir, $"page{i + 1}.bmp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    BmpOptions bmpOptions = new BmpOptions
                    {
                        Source = new FileCreateSource(outputPath, false),
                        MultiPageOptions = new DjvuMultiPageOptions(i)
                    };

                    djvu.Save(outputPath, bmpOptions);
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
 * 1. When you need to extract the first few pages of a DjVu document and save them as BMP files for legacy systems that only accept BMP images.
 * 2. When a C# application must batch‑convert DjVu pages to BMP before applying Floyd‑Steinberg dithering for black‑and‑white printing.
 * 3. When you are building a document‑processing pipeline that reads multi‑page DjVu files and creates separate BMP images for each page to feed into an OCR engine.
 * 4. When you want to generate high‑resolution BMP thumbnails of the initial pages of a DjVu e‑book for preview in a Windows desktop app.
 * 5. When you need to programmatically convert DjVu pages to BMP using Aspose.Imaging so you can later manipulate the bitmap data, such as applying custom filters or compression.
 */
