// HOW-TO: Save JPEG as PNG with 150 DPI Resolution Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-11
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
            string inputPath = "input.jpg";
            string outputPath = "output\\merged.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions();
                pngOptions.ResolutionSettings = new ResolutionSetting(150, 150);
                image.Save(outputPath, pngOptions);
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
 * 1. When you need to convert a high‑resolution JPEG photograph to a PNG file for web publishing while preserving a specific 150 DPI print resolution.
 * 2. When generating printable assets from user‑uploaded JPEGs and must output PNGs with a consistent DPI for downstream layout software.
 * 3. When creating PNG thumbnails from JPEG sources for a catalog and require the thumbnails to retain a defined 150 DPI for accurate size calculations.
 * 4. When automating batch processing of scanned JPEG images and need each resulting PNG to have a uniform resolution for archival standards.
 * 5. When integrating Aspose.Imaging in a C# application to merge JPEG layers and export the final composition as a DPI‑controlled PNG for printing contracts.
 */
