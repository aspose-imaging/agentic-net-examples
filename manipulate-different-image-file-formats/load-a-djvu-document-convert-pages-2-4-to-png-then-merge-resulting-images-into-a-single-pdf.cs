// HOW-TO: Convert DjVu Pages 2 to 4 to PNG and Merge into PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.Sources;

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

            string outputPngDir = "Output\\PngPages";
            Directory.CreateDirectory(outputPngDir);
            string tempCanvasPath = "Output\\temp_canvas.jpg";
            Directory.CreateDirectory(Path.GetDirectoryName(tempCanvasPath));
            string outputPdfPath = "Output\\merged.pdf";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPdfPath));

            List<string> pngPaths = new List<string>();
            List<(int Width, int Height)> sizes = new List<(int, int)>();

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                for (int pageIndex = 1; pageIndex <= 3; pageIndex++) // pages 2‑4 (zero‑based indices 1‑3)
                {
                    string pngPath = Path.Combine(outputPngDir, $"page_{pageIndex + 1}.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(pngPath));

                    PngOptions pngOptions = new PngOptions
                    {
                        Source = new FileCreateSource(pngPath, false),
                        MultiPageOptions = new DjvuMultiPageOptions(pageIndex)
                    };
                    djvu.Save(pngPath, pngOptions);

                    pngPaths.Add(pngPath);
                    using (RasterImage img = (RasterImage)Image.Load(pngPath))
                    {
                        sizes.Add((img.Width, img.Height));
                    }
                }
            }

            int canvasWidth = 0;
            int canvasHeight = 0;
            foreach (var sz in sizes)
            {
                if (sz.Width > canvasWidth) canvasWidth = sz.Width;
                canvasHeight += sz.Height;
            }

            Source tempSource = new FileCreateSource(tempCanvasPath, false);
            JpegOptions jpegOptions = new JpegOptions
            {
                Source = tempSource,
                Quality = 100
            };

            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, canvasWidth, canvasHeight))
            {
                int offsetY = 0;
                for (int i = 0; i < pngPaths.Count; i++)
                {
                    using (RasterImage img = (RasterImage)Image.Load(pngPaths[i]))
                    {
                        var bounds = new Rectangle(0, offsetY, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetY += img.Height;
                    }
                }

                PdfOptions pdfOptions = new PdfOptions();
                canvas.Save(outputPdfPath, pdfOptions);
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
 * 1. When you need to extract specific pages from a DjVu document and create high‑resolution PNG images for web preview or archival.
 * 2. When you must combine selected DjVu pages into a single PDF file for easier distribution or printing.
 * 3. When an application processes scanned books in DjVu format and requires converting certain chapters to PNG before further image analysis.
 * 4. When generating a PDF portfolio that includes only particular pages of a multi‑page DjVu file, such as legal documents or reports.
 * 5. When automating a workflow that converts DjVu pages to PNG for OCR processing and then bundles the results into a consolidated PDF.
 */
