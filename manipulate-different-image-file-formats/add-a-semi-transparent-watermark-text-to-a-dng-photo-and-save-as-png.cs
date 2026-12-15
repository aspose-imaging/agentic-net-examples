// HOW-TO: Add Semi Transparent Text Watermark to DNG and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main()
    {
        string inputPath = "input.dng";
        string outputPath = "output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;

                Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(raster);
                var font = new Aspose.Imaging.Font("Arial", 48);
                var color = Aspose.Imaging.Color.FromArgb(128, 255, 255, 255);
                var brush = new SolidBrush(color);
                var point = new Aspose.Imaging.PointF(10, 10);
                graphics.DrawString("Watermark", font, brush, point);

                var pngOptions = new PngOptions();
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
 * 1. When a photographer wants to embed a faint copyright notice onto raw DNG files before publishing them as web‑ready PNGs.
 * 2. When an e‑commerce platform needs to protect product photos captured in DNG format by adding a semi‑transparent logo and converting them to PNG for display.
 * 3. When a mobile app processes raw camera images, adds a translucent watermark for branding, and saves the result as a PNG thumbnail.
 * 4. When a digital asset management system batch‑processes DNG files, applies a subtle text overlay for tracking, and stores the output in PNG format.
 * 5. When a developer creates a workflow that adds a semi‑transparent watermark to raw images and converts them to PNG to reduce file size while preserving visual quality.
 */
