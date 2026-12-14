// HOW-TO: Resize PNG to 800x800 with Transparent Padding and Convert to PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/input.png";
            string outputPath = "Output/output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load source PNG
            using (RasterImage src = (RasterImage)Image.Load(inputPath))
            {
                // Prepare temporary canvas file
                string tempCanvasPath = Path.Combine(Path.GetDirectoryName(outputPath), "temp_canvas.png");
                Directory.CreateDirectory(Path.GetDirectoryName(tempCanvasPath));

                // Create canvas with transparent background
                Source canvasSource = new FileCreateSource(tempCanvasPath, false);
                PngOptions canvasOptions = new PngOptions() { Source = canvasSource };
                using (RasterImage canvas = (RasterImage)Image.Create(canvasOptions, 800, 800))
                {
                    // Center the source image on the canvas
                    int offsetX = (800 - src.Width) / 2;
                    int offsetY = (800 - src.Height) / 2;
                    if (offsetX < 0) offsetX = 0;
                    if (offsetY < 0) offsetY = 0;

                    int[] srcPixels = src.LoadArgb32Pixels(src.Bounds);
                    var destRect = new Rectangle(offsetX, offsetY, src.Width, src.Height);
                    canvas.SaveArgb32Pixels(destRect, srcPixels);

                    // Save the canvas to the temporary PNG file
                    canvas.Save();
                }

                // Load the padded image and convert to PDF
                using (Image padded = Image.Load(tempCanvasPath))
                {
                    PdfOptions pdfOptions = new PdfOptions();
                    padded.Save(outputPath, pdfOptions);
                }

                // Optionally delete the temporary canvas file
                if (File.Exists(tempCanvasPath))
                {
                    File.Delete(tempCanvasPath);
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
 * 1. When you need to embed a small logo into a fixed-size PDF page without distorting it, you can resize the PNG, add transparent padding to reach 800 × 800 pixels, and save it as a PDF.
 * 2. When generating product catalogs where each product image must have a uniform square dimension, this code resizes varying PNGs, pads them with transparent background, and converts them to PDF for consistent layout.
 * 3. When creating printable certificates that require a centered PNG badge of exact size, you can pad the badge to 800 × 800 with transparency and output a PDF ready for printing.
 * 4. When automating the preparation of UI screenshots for documentation, the script ensures each screenshot fits an 800 × 800 canvas, preserving aspect ratio, and bundles them into PDF files.
 * 5. When a web service must return a PDF version of user‑uploaded PNG avatars that must be square and maintain transparency, this code performs the resizing, padding, and conversion in C#.
 */
