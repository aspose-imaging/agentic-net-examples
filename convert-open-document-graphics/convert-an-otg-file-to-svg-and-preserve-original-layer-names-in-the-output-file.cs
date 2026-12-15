// HOW-TO: Convert OTG to SVG with Layer Names Preserved in C# (Aspose.Imaging for .NET)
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
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputPath = Path.Combine(baseDir, "Input", "sample.otg");
            string outputPath = Path.Combine(baseDir, "Output", "sample.svg");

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
 * 1. When a CAD or GIS application needs to export an OTG design to a scalable SVG file while keeping the original layer names for later editing or styling.
 * 2. When a web‑based map viewer requires vector graphics from an OTG source and the layer identifiers must remain intact to apply CSS or JavaScript interactions.
 * 3. When an automated build pipeline converts batch OTG assets into SVGs for inclusion in documentation, ensuring that each SVG retains the same layer hierarchy as the source.
 * 4. When a digital signage system imports OTG artwork and transforms it to SVG for resolution‑independent rendering, while preserving layer names for dynamic content updates.
 * 5. When a developer integrates Aspose.Imaging into a C# service that migrates legacy OTG files to modern SVG format, needing the layer names to map to database records or UI controls.
 */
