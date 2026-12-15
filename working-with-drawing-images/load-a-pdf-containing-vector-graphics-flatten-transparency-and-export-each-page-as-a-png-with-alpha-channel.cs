// HOW-TO: Export PDF Pages as PNG with Transparency Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-14
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPdfPath = "input.pdf";
            if (!File.Exists(inputPdfPath))
            {
                Console.Error.WriteLine($"File not found: {inputPdfPath}");
                return;
            }

            using (Image pdf = Image.Load(inputPdfPath))
            {
                var multipage = pdf as IMultipageImage;
                int pageCount = multipage?.PageCount ?? 1;

                for (int i = 0; i < pageCount; i++)
                {
                    string outputPath = $"page_{i + 1}.png";

                    string outputDir = Path.GetDirectoryName(outputPath);
                    if (!string.IsNullOrWhiteSpace(outputDir))
                    {
                        Directory.CreateDirectory(outputDir);
                    }

                    Source src = new FileCreateSource(outputPath, false);
                    PngOptions options = new PngOptions()
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        Source = src,
                        MultiPageOptions = new MultiPageOptions(new IntRange(i, 1))
                    };

                    pdf.Save(outputPath, options);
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
 * 1. When you need to convert each page of a vector‑based PDF into separate PNG files that preserve alpha transparency for web thumbnails.
 * 2. When you must flatten PDF transparency before rasterizing so the resulting PNGs display correctly in browsers that support RGBA.
 * 3. When generating assets for a mobile app and require high‑quality PNG images with true‑color and alpha from multi‑page PDFs.
 * 4. When automating a document workflow that extracts individual pages from a PDF and saves them as PNGs for further image processing or OCR.
 * 5. When creating printable overlays where each PDF page’s vector graphics need to be exported as PNGs with an alpha channel for compositing in design tools.
 */
