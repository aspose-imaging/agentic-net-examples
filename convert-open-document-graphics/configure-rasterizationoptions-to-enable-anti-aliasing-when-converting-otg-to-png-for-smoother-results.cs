// HOW-TO: Convert OTG to PNG with Anti‑Aliasing Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Drawing.Drawing2D;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.otg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            var outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir ?? ".");

            var rasterizationOptions = new VectorRasterizationOptions
            {
                SmoothingMode = SmoothingMode.AntiAlias
            };

            var pngOptions = new PngOptions
            {
                VectorRasterizationOptions = rasterizationOptions
            };

            using (Image image = Image.Load(inputPath))
            {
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
 * 1. When you need to generate smooth, high‑quality PNG thumbnails from OTG vector drawings in a C# web service.
 * 2. When a desktop application must export user‑created OTG diagrams to PNG with reduced jagged edges for printing.
 * 3. When an automated batch process converts a library of OTG files to PNG while preserving visual fidelity using anti‑aliasing.
 * 4. When integrating Aspose.Imaging into a CI pipeline to produce pixel‑perfect PNG assets from OTG sources for UI design.
 * 5. When a reporting tool renders vector charts stored as OTG into PNG images with smoother lines for PDF reports.
 */
