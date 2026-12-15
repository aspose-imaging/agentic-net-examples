// HOW-TO: Convert Multi‑Page PDF Maps to Separate SVG Files in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.pdf";
            string outputDir = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (Image pdfImage = Image.Load(inputPath))
            {
                if (pdfImage is IMultipageImage multipageImage)
                {
                    int pageCount = multipageImage.PageCount;
                    for (int i = 0; i < pageCount; i++)
                    {
                        string outputPath = Path.Combine(outputDir, $"page_{i + 1}.svg");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        SvgOptions options = new SvgOptions();
                        options.MultiPageOptions = new MultiPageOptions(new IntRange(i, i + 1));

                        pdfImage.Save(outputPath, options);
                    }
                }
                else
                {
                    Console.Error.WriteLine("The loaded file does not contain multiple pages.");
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
 * 1. When you need to extract each page of a PDF map document as an individual SVG for web‑based interactive mapping.
 * 2. When you want to convert a multi‑page PDF containing vector graphics into scalable SVG files for responsive UI design.
 * 3. When you must preserve geographic vector data while splitting a PDF into separate files for GIS processing.
 * 4. When an application requires batch conversion of PDF pages to SVG to integrate with vector‑based charting libraries.
 * 5. When you need to automate the creation of SVG assets from PDF map sheets for printing or mobile apps.
 */
