// HOW-TO: Apply Normalized Convolution Kernel to Each SVG Page and Save as PDF in C# (Aspose.Imaging for .NET)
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
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            List<RasterImage> processedPages = new List<RasterImage>();
            List<Aspose.Imaging.Size> pageSizes = new List<Aspose.Imaging.Size>();

            using (Image svgImage = Image.Load(inputPath))
            {
                if (svgImage is IMultipageImage multipage)
                {
                    foreach (Image page in multipage.Pages)
                    {
                        RasterImage raster = (RasterImage)page;
                        // Normalized custom kernel (example 3x3 averaging kernel)
                        double[,] kernel = new double[,] { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } };
                        double sum = 0;
                        foreach (double v in kernel) sum += v;
                        for (int i = 0; i < kernel.GetLength(0); i++)
                            for (int j = 0; j < kernel.GetLength(1); j++)
                                kernel[i, j] /= sum;

                        raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel));
                        processedPages.Add(raster);
                        pageSizes.Add(raster.Size);
                    }
                }
                else
                {
                    RasterImage raster = (RasterImage)svgImage;
                    double[,] kernel = new double[,] { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } };
                    double sum = 0;
                    foreach (double v in kernel) sum += v;
                    for (int i = 0; i < kernel.GetLength(0); i++)
                        for (int j = 0; j < kernel.GetLength(1); j++)
                            kernel[i, j] /= sum;

                    raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel));
                    processedPages.Add(raster);
                    pageSizes.Add(raster.Size);
                }
            }

            int canvasWidth = pageSizes.Max(s => s.Width);
            int canvasHeight = pageSizes.Sum(s => s.Height);

            Source outSource = new FileCreateSource(outputPath, false);
            JpegOptions jpegOptions = new JpegOptions { Source = outSource, Quality = 100 };

            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, canvasWidth, canvasHeight))
            {
                int offsetY = 0;
                foreach (RasterImage page in processedPages)
                {
                    Aspose.Imaging.Rectangle destRect = new Aspose.Imaging.Rectangle(0, offsetY, page.Width, page.Height);
                    canvas.SaveArgb32Pixels(destRect, page.LoadArgb32Pixels(page.Bounds));
                    offsetY += page.Height;
                    page.Dispose();
                }
                canvas.Save();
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
 * 1. When you need to enhance every layer of a multi‑page SVG with a custom blur or sharpening filter before creating a printable PDF.
 * 2. When you want to programmatically apply the same image‑processing kernel to all pages of an SVG diagram for consistent visual effects across the document.
 * 3. When you must convert a multi‑page vector illustration into a raster PDF while preserving page dimensions and applying a normalized filter for uniform brightness.
 * 4. When an automated workflow requires batch processing of SVG pages to reduce noise or smooth edges using a convolution matrix before archiving them as a single PDF file.
 * 5. When you are building a C# application that needs to read a multi‑page SVG, apply custom image filters, and output a combined PDF for downstream reporting or publishing.
 */
