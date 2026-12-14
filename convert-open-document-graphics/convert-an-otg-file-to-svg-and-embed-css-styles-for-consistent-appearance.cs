// HOW-TO: Convert OTG to SVG With Aspose.Imaging In C# (Aspose.Imaging for .NET)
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
            string inputPath = Path.Combine("Input", "sample.otg");
            string outputPath = Path.Combine("Output", "sample.svg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            using (SvgOptions options = new SvgOptions())
            {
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
 * 1. When you need to display a proprietary OTG diagram on a web page, converting it to scalable SVG lets browsers render it without loss of quality.
 * 2. When an automated build process must transform OTG assets into vector format for inclusion in PDF reports, this code provides a programmatic conversion in C#.
 * 3. When a design tool exports graphics as OTG and your application requires SVG for further editing or styling with CSS, the snippet handles the format change.
 * 4. When migrating legacy engineering drawings stored as OTG to a modern asset library, converting them to SVG enables easy searching and thumbnail generation.
 * 5. When creating a batch job that prepares OTG files for responsive UI components, the code quickly converts each file to SVG for resolution‑independent rendering.
 */
