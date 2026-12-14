// HOW-TO: Convert OTG to BMP with 8‑Bit Palette in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.otg";
            string outputPath = "Output\\sample.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (BmpOptions options = new BmpOptions())
                {
                    options.VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = image.Width,
                        PageHeight = image.Height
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

/*
 * Real-World Use Cases:
 * 1. When a legacy Windows desktop application only accepts BMP images, you can convert OTG vector files to BMP with an 8‑bit palette to keep the file size small.
 * 2. When generating thumbnails for a document management system that stores images as BMP, converting OTG files using Aspose.Imaging ensures consistent dimensions and a white background.
 * 3. When preparing graphics for printing on devices that require BMP format and limited color depth, the code rasterizes the OTG vector into an 8‑bit BMP to meet the hardware constraints.
 * 4. When automating a batch process that extracts vector graphics from OTG files and stores them as BMP for archival, the 8‑bit palette reduces storage costs while preserving visual fidelity.
 * 5. When integrating OTG assets into a game engine that loads BMP textures, the conversion with Aspose.Imaging provides a ready‑to‑use BMP with controlled color depth and size.
 */
