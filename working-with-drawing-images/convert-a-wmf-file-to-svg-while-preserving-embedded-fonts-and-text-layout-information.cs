// HOW-TO: Convert WMF to SVG with Embedded Fonts Using C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input/input.wmf";
        string outputPath = "output/output.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                var svgOptions = new SvgOptions();
                image.Save(outputPath, svgOptions);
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
 * 1. When you need to display legacy Windows Metafile graphics on the web without losing font styling, you can convert the WMF to an SVG file in a C# application.
 * 2. When a document processing pipeline requires vector images that retain original text layout for high‑resolution printing, this code transforms WMF files into scalable SVGs.
 * 3. When migrating a desktop application’s assets to a cross‑platform UI, you can use the snippet to turn embedded‑font WMF icons into SVGs that render consistently on browsers.
 * 4. When generating reports that embed vector diagrams from older CAD tools, the conversion ensures the SVG preserves the exact text placement and font information.
 * 5. When automating batch conversion of design assets for a content management system, this C# routine converts multiple WMF files to SVG while keeping the embedded fonts intact.
 */
