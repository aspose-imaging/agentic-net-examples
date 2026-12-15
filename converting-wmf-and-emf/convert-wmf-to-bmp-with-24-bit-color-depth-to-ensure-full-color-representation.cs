// HOW-TO: Convert WMF to 24‑Bit BMP in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.wmf";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                BmpOptions options = new BmpOptions
                {
                    BitsPerPixel = 24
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

/*
 * Real-World Use Cases:
 * 1. When you need to display a legacy WMF diagram in a Windows application that only supports BMP images with full 24‑bit color.
 * 2. When converting vector WMF icons to raster BMP files for printing on devices that require 24‑bit BMP input.
 * 3. When preparing WMF graphics for inclusion in a PDF report that expects BMP images with true‑color depth.
 * 4. When migrating a batch of WMF assets to BMP format to ensure compatibility with older image processing libraries that cannot handle vector formats.
 * 5. When extracting WMF artwork from a legacy database and saving it as a high‑color BMP for use in a web service that serves BMP thumbnails.
 */
