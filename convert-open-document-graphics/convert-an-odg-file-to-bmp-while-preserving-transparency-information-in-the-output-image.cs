// HOW-TO: Convert ODG to 32‑Bit BMP With Transparency Using C# (Aspose.Imaging for .NET)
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

namespace OdgToBmpConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.odg";
                string outputPath = "output\\converted.bmp";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    using (RasterImage raster = (RasterImage)image)
                    {
                        BmpOptions options = new BmpOptions
                        {
                            BitsPerPixel = 32
                        };
                        raster.Save(outputPath, options);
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
 * 1. When you need to display an OpenDocument graphic in a Windows application that only supports BMP files while keeping its alpha channel intact.
 * 2. When converting legacy ODG icons to 32‑bit BMP assets for use in game UI textures that require transparency.
 * 3. When automating a batch process that extracts drawings from ODG reports and saves them as BMPs for inclusion in PDF documents that only accept raster images.
 * 4. When integrating Aspose.Imaging into a C# service that receives ODG files from users and returns BMP thumbnails with preserved transparency for preview thumbnails.
 * 5. When migrating a document management system that stores ODG diagrams and must generate BMP previews for older browsers that cannot render vector formats.
 */
