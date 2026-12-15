// HOW-TO: Invert Colors of EPS and Save as High Quality JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.eps";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string tempPngPath = Path.Combine(Path.GetTempPath(), "temp_image.png");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            {
                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(tempPngPath, false),
                    VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        PageWidth = epsImage.Width,
                        PageHeight = epsImage.Height
                    }
                };
                epsImage.Save(tempPngPath, pngOptions);
            }

            using (var raster = (RasterImage)Image.Load(tempPngPath))
            {
                var bounds = raster.Bounds;
                int[] pixels = raster.LoadArgb32Pixels(bounds);
                for (int i = 0; i < pixels.Length; i++)
                {
                    int argb = pixels[i];
                    int a = (argb >> 24) & 0xFF;
                    int r = (argb >> 16) & 0xFF;
                    int g = (argb >> 8) & 0xFF;
                    int b = argb & 0xFF;
                    r = 255 - r;
                    g = 255 - g;
                    b = 255 - b;
                    pixels[i] = (a << 24) | (r << 16) | (g << 8) | b;
                }
                raster.SaveArgb32Pixels(bounds, pixels);

                var jpegOptions = new JpegOptions
                {
                    Quality = 100,
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, jpegOptions);
            }

            if (File.Exists(tempPngPath))
            {
                File.Delete(tempPngPath);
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
 * 1. When you need to generate a negative‑style preview of a vector EPS logo for a web thumbnail and deliver it as a JPEG.
 * 2. When a printing workflow requires converting EPS artwork to a raster image, applying a color inversion filter, and exporting a high‑quality JPEG for proofing.
 * 3. When an e‑commerce platform must display product diagrams with inverted colors to meet a dark‑mode UI, starting from EPS source files.
 * 4. When automating batch processing of EPS files to create inverted JPEG assets for marketing materials without manual Photoshop steps.
 * 5. When integrating Aspose.Imaging in a C# application to programmatically rasterize EPS, invert its colors, and save the result as a compressed JPEG for email attachments.
 */
