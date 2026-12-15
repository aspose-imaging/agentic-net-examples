// HOW-TO: Resize EPS to Double Size and Save as High Resolution PNG in C# (Aspose.Imaging for .NET)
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

namespace EPSResizeExport
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.eps";
                string outputPath = "output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputDir = Path.GetDirectoryName(outputPath);
                Directory.CreateDirectory(outputDir ?? ".");

                using (Image image = Image.Load(inputPath))
                {
                    int newWidth = image.Width * 2;
                    int newHeight = image.Height * 2;

                    image.Resize(newWidth, newHeight);

                    PngOptions pngOptions = new PngOptions();
                    image.Save(outputPath, pngOptions);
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
 * 1. When a designer needs to upscale a vector EPS logo for printing on large banners and deliver a raster PNG with twice the original dimensions.
 * 2. When an e‑commerce platform must generate high‑resolution product thumbnails from EPS artwork to meet marketplace image guidelines.
 * 3. When a publishing workflow requires converting EPS illustrations to PNG files at double size for inclusion in high‑dpi PDFs.
 * 4. When a web application needs to display EPS‑based icons on retina screens, resizing them to double resolution and saving as PNG.
 * 5. When an automated build script must batch‑process EPS assets, enlarge them, and store the results as lossless PNGs for downstream processing.
 */
