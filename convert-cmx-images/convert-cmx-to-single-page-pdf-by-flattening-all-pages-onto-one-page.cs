// HOW-TO: Convert Multi‑Page CMX To Single Page PDF In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Cmx;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.cmx";
            string outputPath = "Output\\result.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            List<RasterImage> pageImages = new List<RasterImage>();

            using (CmxImage cmx = (CmxImage)Image.Load(inputPath))
            {
                for (int i = 0; i < cmx.PageCount; i++)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        var pngOptions = new PngOptions();
                        cmx.Pages[i].Save(ms, pngOptions);
                        ms.Position = 0;
                        RasterImage raster = (RasterImage)Image.Load(ms);
                        pageImages.Add(raster);
                    }
                }
            }

            int canvasWidth = pageImages.Max(img => img.Width);
            int canvasHeight = pageImages.Sum(img => img.Height);

            using (RasterImage canvas = (RasterImage)Image.Create(new JpegOptions(), canvasWidth, canvasHeight))
            {
                int offsetY = 0;
                foreach (RasterImage pageImg in pageImages)
                {
                    var bounds = new Rectangle(0, offsetY, pageImg.Width, pageImg.Height);
                    canvas.SaveArgb32Pixels(bounds, pageImg.LoadArgb32Pixels(pageImg.Bounds));
                    offsetY += pageImg.Height;
                }

                var pdfOptions = new PdfOptions();
                canvas.Save(outputPath, pdfOptions);
            }

            foreach (var img in pageImages)
            {
                img.Dispose();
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
 * 1. When you need to archive a multi‑page CorelDRAW CMX file as a single PDF for easy sharing.
 * 2. When you must embed all CMX pages into one PDF page for printing on continuous‑feed printers.
 * 3. When a workflow requires flattening CMX layers into raster images before converting to PDF.
 * 4. When you want to programmatically generate a PDF report that consolidates each CMX page vertically.
 * 5. When integrating legacy CMX drawings into a .NET application that only supports PDF output.
 */
