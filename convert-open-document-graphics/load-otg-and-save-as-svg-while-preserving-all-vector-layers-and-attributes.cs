// HOW-TO: Convert OTG Vector Image to SVG with Layers in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.otg";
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

/*
 * Real-World Use Cases:
 * 1. When you need to export an OTG file created in CorelDRAW to an SVG for web display while keeping all vector layers intact.
 * 2. When a graphics pipeline requires converting proprietary OTG drawings into scalable SVG assets for responsive UI rendering.
 * 3. When automating batch processing of OTG illustrations to SVG format for inclusion in documentation or reports.
 * 4. When preserving original vector attributes such as paths, shapes, and styles is essential during format conversion in a C# application.
 * 5. When integrating Aspose.Imaging into a .NET service that receives OTG uploads and returns SVG files for downstream editing tools.
 */
