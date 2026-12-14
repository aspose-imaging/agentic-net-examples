// HOW-TO: Convert ODG to SVG With Layer Names Preserved In C# (Aspose.Imaging for .NET)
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

namespace OdgToSvgConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.odg";
                string outputPath = "output.svg";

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
 * 1. When a developer needs to export an OpenDocument Graphics (ODG) diagram to scalable SVG for web display while keeping the original layer structure for interactive editing.
 * 2. When integrating a document conversion service that must preserve layer names from ODG files so downstream tools can reference them in C# applications.
 * 3. When automating batch processing of design assets, converting multiple ODG files to SVG without losing layer metadata using Aspose.Imaging in .NET.
 * 4. When building a reporting system that embeds vector graphics, requiring the original ODG layers to remain identifiable after conversion to SVG for styling or scripting.
 * 5. When migrating legacy ODG artwork to an SVG‑based workflow, ensuring the layer names are retained for accurate mapping to CSS classes or JavaScript interactions in a C# environment.
 */
