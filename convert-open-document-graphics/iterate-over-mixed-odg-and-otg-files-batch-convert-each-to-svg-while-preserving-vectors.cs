// HOW-TO: Batch Convert ODG and OTG Files to SVG in C# (Aspose.Imaging for .NET)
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

namespace BatchConvertOdgOtgToSvg
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputDirectory = "input";
                string outputDirectory = "output";

                // Get all files in the input directory
                string[] allFiles = Directory.GetFiles(inputDirectory);

                foreach (string inputFilePath in allFiles)
                {
                    // Process only .odg and .otg files (case‑insensitive)
                    string extension = Path.GetExtension(inputFilePath);
                    if (!string.Equals(extension, ".odg", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(extension, ".otg", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // Verify the input file exists
                    if (!File.Exists(inputFilePath))
                    {
                        Console.Error.WriteLine($"File not found: {inputFilePath}");
                        return;
                    }

                    // Determine output file path (same name with .svg extension)
                    string outputFilePath = Path.Combine(
                        outputDirectory,
                        Path.GetFileNameWithoutExtension(inputFilePath) + ".svg");

                    // Ensure the output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputFilePath));

                    // Load the ODG/OTG image and save as SVG
                    using (Image image = Image.Load(inputFilePath))
                    {
                        image.Save(outputFilePath, new SvgOptions());
                    }

                    Console.WriteLine($"Converted: {inputFilePath} -> {outputFilePath}");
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
 * 1. When you need to migrate a library of OpenDocument graphics (.odg) and OpenDocument templates (.otg) to scalable SVG for web display, this code automates the batch conversion in C#.
 * 2. When a design workflow requires preserving vector fidelity while converting legacy ODG/OTG assets to SVG for integration with modern UI frameworks, the example provides a simple solution.
 * 3. When an automated build process must generate SVG previews of ODG and OTG diagrams stored in a folder, the loop iterates through the files and saves them as SVG without manual intervention.
 * 4. When you are creating a server‑side service that accepts mixed ODG/OTG uploads and returns SVG responses, this snippet shows how to load each image and export it using Aspose.Imaging.
 * 5. When you need to ensure that all vector drawings in a project are stored in a web‑friendly format, the code scans a directory, filters .odg and .otg extensions, and converts them to SVG while preserving vectors.
 */
