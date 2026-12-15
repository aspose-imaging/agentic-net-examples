// HOW-TO: Save PNG as 24‑Bit Truecolor PNG in C# with Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\source.png";
            string outputPath = "Output\\result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (PngOptions options = new PngOptions())
                {
                    options.ColorType = PngColorType.Truecolor;
                    options.BitDepth = 8;
                    image.Save(outputPath, options);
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
 * 1. When you need to preserve the original image quality while re‑saving PNG files for archival storage.
 * 2. When generating web assets that require lossless 24‑bit PNG images to ensure accurate colors across browsers.
 * 3. When processing scanned documents or screenshots and must output them as true‑color PNGs for further analysis or OCR.
 * 4. When creating a batch job that normalizes various PNG files to a consistent 24‑bit color depth before feeding them into a graphics pipeline.
 * 5. When integrating Aspose.Imaging into a C# service that receives user‑uploaded PNGs and needs to store them in a lossless format with a known bit depth.
 */
