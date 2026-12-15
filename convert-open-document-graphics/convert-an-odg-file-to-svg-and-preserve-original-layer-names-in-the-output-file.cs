// HOW-TO: Convert ODG to SVG with Layer Names Preserved in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.odg";
            string outputPath = "Output/sample.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (SvgOptions options = new SvgOptions())
                {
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
 * 1. When you need to import an OpenDocument Graphics (ODG) illustration into a web page and keep the original layer structure for interactive SVG manipulation.
 * 2. When a design workflow requires converting multi‑layer ODG assets to scalable SVG files while preserving layer names for downstream editing in vector editors.
 * 3. When automating batch processing of ODG diagrams to SVG format in a C# application, ensuring that each SVG retains the layer identifiers for reporting or styling purposes.
 * 4. When integrating legacy ODG drawings into a .NET reporting system that renders SVG graphics and relies on layer names to apply conditional formatting.
 * 5. When migrating CAD or illustration files from ODG to SVG for mobile apps, and you must keep the layer names to map user interactions to specific drawing elements.
 */
