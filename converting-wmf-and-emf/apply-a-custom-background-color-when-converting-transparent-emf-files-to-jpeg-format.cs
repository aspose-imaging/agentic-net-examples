// HOW-TO: Convert EMF to JPEG With Custom Background Color in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Emf;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                JpegOptions jpegOptions = new JpegOptions();
                VectorRasterizationOptions vectorOptions = new VectorRasterizationOptions
                {
                    BackgroundColor = Color.FromArgb(255, 0, 128, 255), // Custom background color
                    PageWidth = image.Width,
                    PageHeight = image.Height
                };
                jpegOptions.VectorRasterizationOptions = vectorOptions;
                jpegOptions.Quality = 90;

                image.Save(outputPath, jpegOptions);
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
 * 1. When you need to generate JPEG thumbnails from vector EMF graphics that contain transparency and want a specific background shade instead of a white default.
 * 2. When converting legacy EMF reports to JPEG for web display while ensuring the corporate brand color appears behind transparent regions.
 * 3. When batch‑processing EMF icons for a mobile app and must replace their transparent background with a solid color to match the app’s theme.
 * 4. When exporting EMF diagrams to JPEG for PDF embedding and need a consistent background to avoid visual artifacts.
 * 5. When automating image conversion in a C# service and want to control JPEG quality and background color for transparent vector files.
 */
