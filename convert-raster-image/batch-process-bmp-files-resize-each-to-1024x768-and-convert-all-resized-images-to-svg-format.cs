// HOW-TO: Batch Resize BMP Images to 1024x768 and Convert to SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDir = "Input";
            string outputDir = "Output";

            if (!Directory.Exists(inputDir))
            {
                Directory.CreateDirectory(inputDir);
                Console.WriteLine($"Input directory created at: {inputDir}. Add BMP files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            string[] bmpFiles = Directory.GetFiles(inputDir, "*.bmp");

            foreach (string bmpPath in bmpFiles)
            {
                if (!File.Exists(bmpPath))
                {
                    Console.Error.WriteLine($"File not found: {bmpPath}");
                    continue;
                }

                using (RasterImage raster = (RasterImage)Image.Load(bmpPath))
                {
                    raster.Resize(1024, 768);

                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(bmpPath);
                    string svgPath = Path.Combine(outputDir, fileNameWithoutExt + ".svg");

                    Directory.CreateDirectory(Path.GetDirectoryName(svgPath));

                    raster.Save(svgPath, new SvgOptions());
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
 * 1. When you need to automatically shrink a collection of legacy BMP screenshots to a standard 1024x768 size before publishing them as scalable SVG graphics.
 * 2. When a desktop application must prepare user‑uploaded BMP files for web display by resizing them and converting them to lightweight vector SVG format in a single batch operation.
 * 3. When a migration script has to transform old BMP assets from a file system into SVG files that can be edited in modern design tools without manual processing.
 * 4. When an automated build pipeline should ensure all BMP icons are uniformly resized and stored as SVGs for consistent rendering across different screen resolutions.
 * 5. When a reporting tool generates charts as BMP images and you want to convert the batch of charts to scalable SVGs after resizing them to fit a predefined layout.
 */
