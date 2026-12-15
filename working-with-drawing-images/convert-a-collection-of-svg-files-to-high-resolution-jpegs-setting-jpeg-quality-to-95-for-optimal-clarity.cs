// HOW-TO: Batch Convert SVG Files to High‑Resolution JPEGs with 95% Quality in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDir = "InputSvgs";
            string outputDir = "OutputJpegs";

            if (!Directory.Exists(inputDir))
            {
                Directory.CreateDirectory(inputDir);
                Console.WriteLine($"Input directory created at: {inputDir}. Add SVG files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            string[] svgFiles = Directory.GetFiles(inputDir, "*.svg");
            foreach (string inputPath in svgFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDir, fileName + ".jpg");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
                {
                    JpegOptions jpegOptions = new JpegOptions
                    {
                        Quality = 95,
                        ResolutionSettings = new Aspose.Imaging.ResolutionSetting(300, 300),
                        VectorRasterizationOptions = new SvgRasterizationOptions
                        {
                            PageWidth = image.Width,
                            PageHeight = image.Height
                        }
                    };
                    image.Save(outputPath, jpegOptions);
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
 * 1. When you need to generate print‑ready JPEG images from a set of SVG logos for a marketing brochure.
 * 2. When an e‑commerce platform requires high‑resolution product thumbnails derived from vector SVG assets.
 * 3. When a web service must batch‑process user‑uploaded SVG diagrams into JPEGs for faster browser rendering.
 * 4. When a desktop application needs to archive vector illustrations as JPEGs with consistent 300 dpi resolution and quality.
 * 5. When automating the preparation of SVG icons for inclusion in a PDF report that only supports raster images.
 */
