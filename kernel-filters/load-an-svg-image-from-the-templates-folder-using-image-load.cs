// HOW-TO: Load SVG From Templates Folder and Save As PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace SvgLoader
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "templates/sample.svg";
                string outputPath = "output/sample.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    // Save as PNG to demonstrate successful load
                    var pngOptions = new PngOptions();
                    image.Save(outputPath, pngOptions);
                }

                Console.WriteLine($"SVG loaded and saved as PNG to: {outputPath}");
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
 * 1. When you need to convert a vector SVG logo stored in a templates directory to a raster PNG for web display.
 * 2. When generating thumbnail previews of SVG diagrams in a batch process that reads files from a predefined folder.
 * 3. When validating that an SVG asset can be successfully loaded before applying further image transformations.
 * 4. When integrating Aspose.Imaging into a C# service that receives SVG templates and outputs PNG files for email attachments.
 * 5. When automating the creation of PNG assets from SVG design files during a CI/CD pipeline.
 */
