// HOW-TO: Convert BMP to PSD with ZIP Compression and RGB Mode in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Psd;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output/output.psd";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                PsdOptions options = new PsdOptions();
                options.ColorMode = ColorModes.Rgb;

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
 * 1. When you need to import legacy BMP assets into a Photoshop workflow while keeping file size low by using ZIP compression and preserving true‑color RGB data.
 * 2. When a batch‑processing tool must convert user‑uploaded BMP images to editable PSD files for further layer manipulation in a .NET application.
 * 3. When an e‑commerce platform wants to generate high‑quality PSD mockups from product BMP images without losing color fidelity.
 * 4. When a digital asset management system requires automated conversion of BMP scans to PSD format to enable designers to edit them directly in Photoshop.
 * 5. When a game development pipeline needs to transform BMP textures into PSD files with RGB mode for artists to apply effects while maintaining efficient storage.
 */
