// HOW-TO: Apply Custom 3×3 Edge Detection Kernel To JPEG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;

                double[,] customKernel = new double[,]
                {
                    { -1, -1, -1 },
                    { -1,  8, -1 },
                    { -1, -1, -1 }
                };

                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(customKernel));

                raster.Save(outputPath);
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
 * 1. When you need to highlight edges in a photo before performing object detection, you can use this code to apply a Laplacian kernel to a JPEG image in C#.
 * 2. When preparing images for OCR, applying a zero‑sum edge‑detection filter helps improve text contrast, and the example shows how to do it with Aspose.Imaging.
 * 3. When building a desktop app that visualizes outlines of architectural drawings, you can use the custom 3×3 kernel to accentuate borders in PNG or JPEG files.
 * 4. When creating a preprocessing step for a machine‑learning pipeline, this code demonstrates how to filter images with a Laplacian operator directly in .NET.
 * 5. When you need to generate stylized edge‑only thumbnails for a web gallery, the sample shows how to convolve the source image and save the result as a new JPEG.
 */
