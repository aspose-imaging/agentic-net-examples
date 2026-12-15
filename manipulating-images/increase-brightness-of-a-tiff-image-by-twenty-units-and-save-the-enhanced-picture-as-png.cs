// HOW-TO: Increase TIFF Brightness By 20 And Save As PNG In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.tif";
            string outputPath = "output\\enhanced.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.AdjustBrightness(20);
                image.Save(outputPath, new PngOptions());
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
 * 1. When you need to enhance the visibility of scanned TIFF documents with Aspose.Imaging for .NET before converting them to PNG for web display.
 * 2. When a batch job must correct underexposed satellite TIFF imagery by increasing brightness 20 units and saving the results as PNG using C#.
 * 3. When a medical imaging application converts TIFF scans to PNG while applying a fixed brightness boost with Aspose.Imaging in a .NET environment.
 * 4. When a photo‑editing tool automates the preparation of archival TIFF photos by brightening them 20 levels and exporting PNG files via C# code.
 * 5. When a reporting system generates PNG charts from TIFF source files and requires a consistent 20‑unit brightness adjustment using Aspose.Imaging for .NET.
 */
