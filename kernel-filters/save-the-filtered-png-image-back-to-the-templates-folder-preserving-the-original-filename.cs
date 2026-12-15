// HOW-TO: Save PNG With Avg Filter And Maximum Compression In C# (Aspose.Imaging for .NET)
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

namespace ImageFilterApp
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "templates/sample.png";
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = "templates/sample.png";
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    PngOptions options = new PngOptions
                    {
                        FilterType = PngFilterType.Avg,
                        ColorType = PngColorType.TruecolorWithAlpha,
                        CompressionLevel = 9
                    };

                    image.Save(outputPath, options);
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
 * 1. When you need to reduce the file size of a PNG template while keeping its original name for web deployment.
 * 2. When you want to apply the PNG average filter to improve image quality before saving it back to the same folder.
 * 3. When you must preserve the original filename of a PNG asset after adjusting its compression level for faster loading.
 * 4. When you are automating a batch process that updates PNG assets in a templates directory with specific color type and compression settings.
 * 5. When you need to ensure a PNG image retains truecolor with alpha and uses the highest compression without creating a new file copy.
 */
