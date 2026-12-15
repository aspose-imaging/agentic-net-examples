// HOW-TO: Apply Sharpen5x5 Filter to Even Pages of a Multi‑Page PNG in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.png";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipageImage)
                {
                    for (int i = 0; i < multipageImage.PageCount; i++)
                    {
                        if (i % 2 == 0)
                        {
                            using (Image page = multipageImage.Pages[i])
                            {
                                if (page is RasterImage raster)
                                {
                                    raster.Filter(raster.Bounds,
                                        new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(
                                            Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Sharpen5x5));
                                }
                            }
                        }
                    }
                }

                PngOptions options = new PngOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to enhance the clarity of every second page in a multi‑page PNG document, such as sharpening scanned report pages before publishing.
 * 2. When processing a multi‑page PNG sprite sheet and you want to selectively sharpen only the even‑indexed frames to improve visual detail without affecting odd frames.
 * 3. When preparing a multi‑page PNG for printing and you must apply a stronger edge definition to even pages to meet specific print quality standards.
 * 4. When building an automated image pipeline that conditionally applies a 5×5 sharpen filter to even pages of a PNG archive to reduce file size while preserving important details.
 * 5. When creating a PDF‑like booklet from a multi‑page PNG and you need to sharpen the even‑numbered pages to make text and graphics more legible for end users.
 */
