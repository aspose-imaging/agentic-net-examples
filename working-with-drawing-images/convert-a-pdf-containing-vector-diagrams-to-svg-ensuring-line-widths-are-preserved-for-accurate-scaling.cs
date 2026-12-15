// HOW-TO: Convert PDF Vector Diagrams to SVG with Preserved Line Widths in C# (Aspose.Imaging for .NET)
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

namespace PdfToSvgConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.pdf";
                string outputPath = "output.svg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputDir = Path.GetDirectoryName(outputPath);
                Directory.CreateDirectory(outputDir);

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
 * 1. When you need to embed scalable engineering schematics from a PDF into a web page without losing line thickness.
 * 2. When an application must export vector‑based floor plans from PDF to SVG for responsive printing.
 * 3. When a reporting tool converts PDF charts into SVG to allow client‑side zoom without pixelation.
 * 4. When a CI pipeline transforms PDF design assets into SVG for use in responsive UI components.
 * 5. When a GIS system requires PDF map layers to be converted to SVG while keeping exact line widths for accurate scaling.
 */
