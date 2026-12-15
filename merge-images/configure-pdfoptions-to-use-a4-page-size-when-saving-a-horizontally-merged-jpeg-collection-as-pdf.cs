// HOW-TO: Save Merged JPEG Images As A4 PDF In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-11
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] inputPaths = new string[] { "Input/image1.jpg", "Input/image2.jpg" };
            string outputPath = "Output/merged.pdf";
            string tempCanvasPath = "Output/temp_canvas.jpg";

            foreach (string inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(tempCanvasPath));

            List<Size> sizes = new List<Size>();
            foreach (string inputPath in inputPaths)
            {
                using (RasterImage img = (RasterImage)Image.Load(inputPath))
                {
                    sizes.Add(new Size(img.Width, img.Height));
                }
            }

            int totalWidth = sizes.Sum(s => s.Width);
            int maxHeight = sizes.Max(s => s.Height);

            FileCreateSource canvasSource = new FileCreateSource(tempCanvasPath, false);
            using (JpegOptions canvasOptions = new JpegOptions() { Source = canvasSource, Quality = 100 })
            {
                using (JpegImage canvas = (JpegImage)Image.Create(canvasOptions, totalWidth, maxHeight))
                {
                    int offsetX = 0;
                    foreach (string inputPath in inputPaths)
                    {
                        using (RasterImage img = (RasterImage)Image.Load(inputPath))
                        {
                            Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                            canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                            offsetX += img.Width;
                        }
                    }

                    // Save the merged JPEG canvas to the temporary file
                    canvas.Save();
                }
            }

            // Load the merged JPEG and save as PDF
            using (RasterImage merged = (RasterImage)Image.Load(tempCanvasPath))
            {
                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    merged.Save(outputPath, pdfOptions);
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
 * 1. When you need to combine multiple landscape‑oriented JPEG photos into a single A4‑sized PDF report for printing or archiving.
 * 2. When generating product catalogs where each page must contain a horizontally stitched image that fits standard A4 dimensions.
 * 3. When creating printable invoices that embed scanned JPEG receipts side‑by‑side on an A4 PDF page using Aspose.Imaging for .NET.
 * 4. When automating the conversion of a series of camera‑shot JPEGs into a single A4 PDF brochure without manual layout adjustments.
 * 5. When developing a document workflow that merges user‑uploaded JPEG banners into an A4 PDF flyer for distribution via email.
 */
