// HOW-TO: Convert ODG to PNG with Anti‑Aliasing Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "Input\\sample.odg";
                string outputPath = "Output\\sample.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    using (PngOptions options = new PngOptions())
                    {
                        options.VectorRasterizationOptions = new VectorRasterizationOptions
                        {
                            BackgroundColor = Color.White,
                            PageWidth = image.Width,
                            PageHeight = image.Height,
                            SmoothingMode = SmoothingMode.AntiAlias
                        };

                        image.Save(outputPath, options);
                    }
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
 * 1. When you need to generate high‑quality PNG thumbnails from ODG drawings for web previews, applying anti‑aliasing for smoother edges.
 * 2. When exporting OpenDocument graphics to PNG for inclusion in reports or PDFs while preserving visual fidelity through vector rasterization.
 * 3. When building a batch conversion tool that processes multiple ODG files into PNG assets with a white background and consistent page size.
 * 4. When integrating Aspose.Imaging into a C# application to render ODG diagrams with reduced jagged lines for UI display.
 * 5. When automating the creation of PNG assets from ODG source files for mobile apps, ensuring anti‑aliased rendering improves readability on small screens.
 */
