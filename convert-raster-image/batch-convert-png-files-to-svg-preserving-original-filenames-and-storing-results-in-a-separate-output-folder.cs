// HOW-TO: Batch Convert PNG Files to SVG with Original Filenames in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace BatchPngToSvg
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputFolder = "input";
                string outputFolder = "output";

                // Ensure the output directory exists
                Directory.CreateDirectory(outputFolder);

                // Get all PNG files in the input folder
                string[] pngFiles = Directory.GetFiles(inputFolder, "*.png");

                foreach (string inputPath in pngFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        continue;
                    }

                    // Build output path with same filename but .svg extension
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".svg");

                    // Ensure the directory for the output file exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load PNG and save as SVG
                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new SvgOptions();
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to automatically transform a large collection of PNG icons into scalable SVG graphics for responsive web design.
 * 2. When you want to generate SVG versions of product photos stored in a folder while keeping the original file names for easy reference.
 * 3. When a CI/CD pipeline must convert PNG assets to SVG before publishing a mobile app to reduce bundle size.
 * 4. When you are migrating legacy PNG assets to vector format for printing workflows and need the results saved in a separate output directory.
 * 5. When you need to script a one‑click batch conversion of PNG diagrams to SVG for inclusion in documentation without manual file handling.
 */
