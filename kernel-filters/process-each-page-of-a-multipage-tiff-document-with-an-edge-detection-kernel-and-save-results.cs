// HOW-TO: Apply Edge Detection To Each Page Of A Multi‑Page TIFF In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output\\processed.tif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (TiffImage tiff = (TiffImage)Image.Load(inputPath))
            {
                double[,] customKernel = new double[,]
                {
                    { -1, -1, -1 },
                    { -1,  8, -1 },
                    { -1, -1, -1 }
                };

                foreach (TiffFrame frame in tiff.Frames)
                {
                    tiff.ActiveFrame = frame;
                    RasterImage raster = (RasterImage)tiff;
                    raster.Filter(raster.Bounds, new ConvolutionFilterOptions(customKernel));
                }

                tiff.Save(outputPath);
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
 * 1. When you need to highlight edges in every frame of a scanned multi‑page document before OCR or analysis.
 * 2. When you want to automatically enhance the outlines of each page in a TIFF archive for visual inspection.
 * 3. When a batch process must apply a custom convolution filter to all pages of a multi‑page TIFF for quality control in a printing workflow.
 * 4. When you are building a C# application that extracts and saves edge‑enhanced versions of each page for archival or comparison purposes.
 * 5. When you need to preprocess each frame of a multi‑page medical image (e.g., radiology TIFF) with edge detection to improve feature visibility.
 */
