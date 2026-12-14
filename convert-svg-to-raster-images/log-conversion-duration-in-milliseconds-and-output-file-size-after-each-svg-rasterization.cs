// HOW-TO: Measure SVG to PNG Conversion Time and Output Size in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/sample.svg";
        string outputPath = "Output/sample.png";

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
                var start = DateTime.Now;

                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        BackgroundColor = Aspose.Imaging.Color.White,
                        PageWidth = image.Width,
                        PageHeight = image.Height
                    }
                };

                image.Save(outputPath, pngOptions);

                var end = DateTime.Now;
                var durationMs = (end - start).TotalMilliseconds;
                var fileSize = new FileInfo(outputPath).Length;

                Console.WriteLine($"Converted {Path.GetFileName(inputPath)} to {Path.GetFileName(outputPath)} in {durationMs} ms, size: {fileSize} bytes.");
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
 * 1. When you need to benchmark how long an SVG rasterization to PNG takes in a C# application.
 * 2. When you want to log the resulting PNG file size after converting vector graphics for storage optimization.
 * 3. When building a server‑side image service that must report conversion latency and output size to clients.
 * 4. When performing batch processing of SVG assets and need to monitor performance metrics for each file.
 * 5. When troubleshooting rendering issues and require precise timing and size data to compare different rasterization settings.
 */
