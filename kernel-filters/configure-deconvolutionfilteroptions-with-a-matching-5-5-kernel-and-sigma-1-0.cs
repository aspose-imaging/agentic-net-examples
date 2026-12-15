// HOW-TO: Apply 5x5 Gaussian Deconvolution Filter to JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                double[,] kernel = ConvolutionFilter.GetGaussian(5, 1.0);
                var deconvOptions = new DeconvolutionFilterOptions(kernel);
                image.Filter(image.Bounds, deconvOptions);

                var saveOptions = new JpegOptions();
                image.Save(outputPath, saveOptions);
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
 * 1. When you need to sharpen a blurred photograph by applying a Gaussian deconvolution filter before saving it as a JPEG file.
 * 2. When processing scanned documents in a C# application to enhance text clarity using a 5×5 deconvolution kernel.
 * 3. When preparing satellite imagery for analysis by reducing atmospheric blur with a Gaussian deconvolution filter.
 * 4. When improving medical X‑ray images in a .NET workflow to aid diagnosis by applying a Gaussian deconvolution filter.
 * 5. When building a forensic tool that restores details in low‑resolution security camera footage using Aspose.Imaging’s deconvolution filter.
 */
