// HOW-TO: Deskew PSD Image, Set Text Rendering Hint, Export To PDF In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.psd";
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
                if (!raster.IsCached) raster.CacheData();

                raster.NormalizeAngle(false, Aspose.Imaging.Color.LightGray);

                Graphics graphics = new Graphics(raster);
                graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixel;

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
 * 1. When you need to correct the tilt of a Photoshop PSD file before generating a printable PDF with crisp text rendering.
 * 2. When an automated workflow must convert scanned PSD designs into PDF reports while ensuring text appears with single‑bit per pixel clarity.
 * 3. When a web service processes user‑uploaded PSD artwork, deskews it, applies a specific text rendering mode, and returns a PDF for download.
 * 4. When a batch job prepares marketing assets by straightening PSD images and exporting them to PDF for archival with consistent text quality.
 * 5. When a desktop application needs to load a PSD, normalize its angle, set a low‑resolution text hint, and save the result as a PDF for lightweight distribution.
 */
