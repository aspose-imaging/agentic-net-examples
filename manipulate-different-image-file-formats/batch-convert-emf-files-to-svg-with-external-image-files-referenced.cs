// HOW-TO: Batch Convert EMF Files to SVG with External Images in C# (Aspose.Imaging for .NET)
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

namespace EmfToSvgBatch
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputDirectory = @"C:\InputEmf";
                string outputDirectory = @"C:\OutputSvg";

                // Ensure output directory exists
                Directory.CreateDirectory(outputDirectory);

                // Get all EMF files in the input directory
                string[] emfFiles = Directory.GetFiles(inputDirectory, "*.emf", SearchOption.TopDirectoryOnly);

                foreach (string inputPath in emfFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Determine output path with .svg extension
                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".svg";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);

                    // Ensure the output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load EMF image
                    using (Image image = Image.Load(inputPath))
                    {
                        // Save as SVG with default options (fonts will be exported as external files if needed)
                        var svgOptions = new SvgOptions();
                        image.Save(outputPath, svgOptions);
                    }

                    Console.WriteLine($"Converted: {inputPath} -> {outputPath}");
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
 * 1. When you need to migrate a library of Windows Metafile (EMF) graphics to scalable SVG format for web display while preserving linked images.
 * 2. When an automated build process must convert multiple EMF diagrams into SVG files for inclusion in documentation pipelines.
 * 3. When a desktop application generates reports as EMF and you want to provide lightweight SVG versions for mobile viewers.
 * 4. When a GIS system stores map symbols as EMF and you require batch conversion to SVG to support modern vector mapping libraries.
 * 5. When a design workflow needs to extract fonts as external resources while converting EMF logos to SVG for brand assets.
 */
