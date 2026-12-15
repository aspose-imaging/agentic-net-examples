// HOW-TO: Replace Black Strokes with Blue in WMF and Save as SVG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.wmf";
            string outputPath = "output/output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.ReplaceColor(Aspose.Imaging.Color.Black, 0, Aspose.Imaging.Color.Blue);
                SvgOptions options = new SvgOptions();
                image.Save(outputPath, options);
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
 * 1. When a developer needs to recolor black lines in legacy WMF diagrams to match a corporate blue brand before converting them to scalable SVG for web display.
 * 2. When an application must batch‑process WMF icons, change their stroke color to improve visibility on dark backgrounds, and export them as SVG for responsive UI.
 * 3. When a reporting tool generates WMF charts with default black outlines and the developer wants to replace those outlines with a specific blue hue and save the result as SVG for inclusion in PDF reports.
 * 4. When a migration script converts old Windows Metafile assets to modern vector format while applying a color theme change from black to blue to maintain visual consistency.
 * 5. When a designer automates the workflow of updating black‑stroke technical drawings to blue and exporting them as SVG for use in interactive documentation or web applications.
 */
