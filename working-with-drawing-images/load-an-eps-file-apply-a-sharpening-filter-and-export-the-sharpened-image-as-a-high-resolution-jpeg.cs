// HOW-TO: Sharpen EPS Image and Export as High Resolution JPEG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.eps";
            string outputPath = "output/high_res_output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string tempPngPath = Path.Combine(Path.GetTempPath(), "temp_eps.png");
            Directory.CreateDirectory(Path.GetDirectoryName(tempPngPath));

            var pngOptions = new PngOptions
            {
                ColorType = PngColorType.Truecolor,
                VectorRasterizationOptions = new EpsRasterizationOptions
                {
                    PageWidth = 2000,
                    PageHeight = 2000
                }
            };

            using (var epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            {
                epsImage.Save(tempPngPath, pngOptions);
            }

            using (var rasterImage = (RasterImage)Image.Load(tempPngPath))
            {
                var sharpenOptions = new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions();
                rasterImage.Filter(rasterImage.Bounds, sharpenOptions);

                var jpegOptions = new JpegOptions
                {
                    Quality = 100
                };

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                rasterImage.Save(outputPath, jpegOptions);
            }

            File.Delete(tempPngPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to convert a vector EPS logo into a crisp, high‑resolution JPEG for web or print while enhancing edge detail with a sharpening filter.
 * 2. When a printing workflow requires rasterizing large EPS artwork at 2000×2000 pixels, applying sharpening, and saving it as a high‑quality JPEG for downstream color‑managed pipelines.
 * 3. When an e‑commerce platform must display product illustrations originally supplied as EPS files, and you want to generate sharpened JPEG thumbnails at a specific resolution.
 * 4. When automating batch processing of design assets, you need to load each EPS, rasterize to PNG temporarily, sharpen the raster image, and output a high‑quality JPEG for archival.
 * 5. When integrating Aspose.Imaging into a C# application to improve the visual sharpness of scanned EPS diagrams before embedding them into a PDF or presentation as JPEG images.
 */
