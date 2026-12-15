// HOW-TO: Convert EPS to JPEG in C# Using Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Eps;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.eps";
        string outputPath = "output/output.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (var epsImage = (EpsImage)Image.Load(inputPath))
            {
                var jpegOptions = new JpegOptions();
                epsImage.Save(outputPath, jpegOptions);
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
 * 1. When a developer needs to generate web‑friendly JPEG previews from vector EPS artwork for an online catalog.
 * 2. When an automated build process must convert EPS logos supplied by designers into JPEG thumbnails for a mobile app.
 * 3. When a document‑management system receives EPS files and must store them as JPEGs to reduce storage size and improve compatibility.
 * 4. When a C# service has to transform EPS graphics into JPEG images for email newsletters that only support raster formats.
 * 5. When a batch‑processing tool must read EPS files, apply Aspose.Imaging conversion, and output JPEGs for downstream image‑analysis pipelines.
 */
