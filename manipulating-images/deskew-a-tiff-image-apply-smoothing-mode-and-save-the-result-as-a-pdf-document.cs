// HOW-TO: Deskew TIFF Image, Apply Anti-Alias Smoothing, Save as PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.tif");
            string outputPath = Path.Combine("Output", "result.pdf");
            string tempCanvasPath = Path.Combine("Output", "temp_canvas.bmp");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                raster.NormalizeAngle(false, Aspose.Imaging.Color.White);

                BmpOptions bmpOptions = new BmpOptions
                {
                    Source = new FileCreateSource(tempCanvasPath, false)
                };

                using (Image canvas = Image.Create(bmpOptions, raster.Width, raster.Height))
                {
                    Graphics graphics = new Graphics(canvas);
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.DrawImage(raster, 0, 0);
                    canvas.Save(outputPath, new PdfOptions());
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
 * 1. When you need to correct the rotation of scanned TIFF documents before converting them to searchable PDF files.
 * 2. When you want to improve the visual quality of a TIFF image by applying anti‑alias smoothing before embedding it in a PDF report.
 * 3. When an automated workflow must normalize the angle of multi‑page TIFF scans and generate a single PDF for archival storage.
 * 4. When a web service processes user‑uploaded TIFF images, deskews them, and returns a PDF with clean edges for printing.
 * 5. When a desktop application needs to programmatically convert skewed TIFF graphics into PDF while preserving a white background and applying high‑quality rendering.
 */
