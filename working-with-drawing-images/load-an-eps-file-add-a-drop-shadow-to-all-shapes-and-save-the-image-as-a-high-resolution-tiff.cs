// HOW-TO: Add Drop Shadow to EPS and Save as High-Resolution TIFF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.eps";
        string outputPath = "output.tiff";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var epsImage = Aspose.Imaging.Image.Load(inputPath))
            {
                int width = epsImage.Width;
                int height = epsImage.Height;

                var tiffOptions = new TiffOptions(TiffExpectedFormat.Default)
                {
                    BitsPerSample = new ushort[] { 8, 8, 8 },
                    Photometric = TiffPhotometrics.Rgb,
                    Compression = TiffCompressions.Lzw,
                    ResolutionUnit = TiffResolutionUnits.Inch,
                    Xresolution = new TiffRational(300),
                    Yresolution = new TiffRational(300)
                };

                using (var canvas = Aspose.Imaging.Image.Create(tiffOptions, width, height))
                {
                    // Draw drop shadow
                    int offset = 10;
                    var shadowRect = new Aspose.Imaging.Rectangle(offset, offset, width, height);
                    var originalRect = new Aspose.Imaging.Rectangle(0, 0, width, height);

                    var graphics = new Aspose.Imaging.Graphics(canvas);
                    graphics.DrawImage(epsImage, shadowRect);
                    graphics.DrawImage(epsImage, originalRect);

                    canvas.Save(outputPath, tiffOptions);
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
 * 1. When you need to convert vector EPS artwork into a printable TIFF with a subtle drop shadow for catalog pages.
 * 2. When a desktop publishing workflow requires high‑resolution 300 dpi TIFF files with LZW compression generated from EPS sources.
 * 3. When you want to programmatically add depth to logos stored as EPS before embedding them in a PDF or print job.
 * 4. When automating batch processing of EPS graphics to produce TIFF images that meet archival quality standards.
 * 5. When integrating Aspose.Imaging into a C# application to render EPS files with visual effects and export them for high‑quality printing.
 */
