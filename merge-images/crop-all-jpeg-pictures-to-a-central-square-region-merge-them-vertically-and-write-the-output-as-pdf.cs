// HOW-TO: Crop JPEGs to Center Square and Merge Vertically into PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Input");
            string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(inputDirectory);
            Directory.CreateDirectory(outputDirectory);
            string outputPdfPath = Path.Combine(outputDirectory, "merged.pdf");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPdfPath));

            string[] allFiles = Directory.GetFiles(inputDirectory);
            List<string> jpegFiles = new List<string>();
            foreach (string file in allFiles)
            {
                string ext = Path.GetExtension(file).ToLowerInvariant();
                if (ext == ".jpg" || ext == ".jpeg")
                {
                    jpegFiles.Add(file);
                }
            }

            if (jpegFiles.Count == 0)
            {
                Console.WriteLine("No JPEG files found.");
                return;
            }

            List<int[]> pixelDataList = new List<int[]>();
            List<int> widths = new List<int>();
            List<int> heights = new List<int>();

            foreach (string inputPath in jpegFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (RasterImage img = (RasterImage)Image.Load(inputPath))
                {
                    if (!img.IsCached)
                        img.CacheData();

                    int size = Math.Min(img.Width, img.Height);
                    int offsetX = (img.Width - size) / 2;
                    int offsetY = (img.Height - size) / 2;
                    Rectangle cropRect = new Rectangle(offsetX, offsetY, size, size);
                    img.Crop(cropRect);

                    int[] pixels = img.LoadArgb32Pixels(img.Bounds);
                    pixelDataList.Add(pixels);
                    widths.Add(img.Width);
                    heights.Add(img.Height);
                }
            }

            int canvasWidth = widths.Max();
            int canvasHeight = heights.Sum();

            using (JpegOptions jpegOptions = new JpegOptions())
            {
                using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, canvasWidth, canvasHeight))
                {
                    int offsetY = 0;
                    for (int i = 0; i < pixelDataList.Count; i++)
                    {
                        int w = widths[i];
                        int h = heights[i];
                        int[] pixels = pixelDataList[i];
                        Rectangle destRect = new Rectangle(0, offsetY, w, h);
                        canvas.SaveArgb32Pixels(destRect, pixels);
                        offsetY += h;
                    }

                    using (PdfOptions pdfOptions = new PdfOptions())
                    {
                        canvas.Save(outputPdfPath, pdfOptions);
                    }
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
 * 1. When you need to create a printable PDF portfolio by cropping each photo to a centered square and stacking them vertically.
 * 2. When generating a PDF report that shows a series of product images uniformly sized without distortion.
 * 3. When preparing thumbnail sheets for a marketing campaign where all JPEGs must be centered and combined into a single PDF.
 * 4. When automating the conversion of a folder of user‑uploaded photos into a single PDF for archival or email attachment.
 * 5. When building a C# application that extracts the central region of each JPEG, aligns them in a vertical strip, and saves the result as a PDF using Aspose.Imaging.
 */
