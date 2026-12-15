// HOW-TO: Convert CMX File to SVG Preserving Vector Shapes and Text in C# (Aspose.Imaging for .NET)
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

namespace CmxToSvgConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.cmx";
                string outputPath = "output/output.svg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var options = new SvgOptions();
                    image.Save(outputPath, options);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to migrate legacy CorelDRAW CMX artwork to a web‑friendly SVG format without losing editable vector paths or text.
 * 2. When an automated build process must batch‑convert CMX design files to scalable SVGs for responsive UI rendering.
 * 3. When a document management system stores CMX files and you want to generate preview thumbnails in SVG for fast browser display.
 * 4. When integrating a C# application with a graphics pipeline that requires vector input, and you must transform CMX drawings into SVG for downstream processing.
 * 5. When preserving the original text layers is essential for later text extraction or localization after converting CMX to SVG.
 */
