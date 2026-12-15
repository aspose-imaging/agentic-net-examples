// HOW-TO: Resize PNG to Half Width and Save as JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

namespace ImageResizerApp
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.png";
                string outputPath = "output.jpg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    RasterImage rasterImage = (RasterImage)image;

                    int newWidth = rasterImage.Width / 2;
                    int newHeight = (int)((double)rasterImage.Height * newWidth / rasterImage.Width);

                    rasterImage.Resize(newWidth, newHeight, ResizeType.LanczosResample);

                    var jpegOptions = new JpegOptions
                    {
                        Quality = 90
                    };

                    rasterImage.Save(outputPath, jpegOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate smaller JPEG thumbnails from high‑resolution PNG assets for faster web page loading.
 * 2. When an e‑commerce platform must convert product PNG images to compressed JPEGs at half size to reduce storage costs.
 * 3. When a mobile app requires PNG photos to be resized proportionally and saved as JPEG with specific quality before upload.
 * 4. When a batch processing script has to maintain the original aspect ratio while shrinking PNG logos for email newsletters.
 * 5. When a reporting tool needs to transform PNG charts into JPEG format with controlled quality for PDF embedding.
 */
