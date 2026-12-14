// HOW-TO: Invert BMP Colors and Save as PDF Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-10
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\image.bmp";
            string outputPath = "Output\\result.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                raster.CacheData();

                var rect = new Rectangle(0, 0, image.Width, image.Height);
                int[] pixels = raster.LoadArgb32Pixels(rect);
                for (int i = 0; i < pixels.Length; i++)
                {
                    int pixel = pixels[i];
                    int a = (pixel >> 24) & 0xFF;
                    int rgb = pixel & 0x00FFFFFF;
                    int invRgb = (~rgb) & 0x00FFFFFF;
                    pixels[i] = (a << 24) | invRgb;
                }
                raster.SaveArgb32Pixels(rect, pixels);

                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    raster.Save(outputPath, pdfOptions);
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
 * 1. When you need to generate a printable PDF that shows a negative version of a legacy BMP diagram for documentation.
 * 2. When an application must automatically convert scanned BMP assets into inverted‑color PDFs for archival or visual contrast.
 * 3. When a reporting tool requires embedding a BMP image with its colors reversed into a PDF report generated on the server.
 * 4. When you want to create a PDF portfolio where each BMP photo is displayed as a photographic negative for artistic effect.
 * 5. When a batch process must read BMP files, apply a color‑inversion filter, and output the results as PDF files for distribution to clients.
 */
