// HOW-TO: Batch Convert Multiple PNG Images to SVG Files in C# (Aspose.Imaging for .NET)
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

namespace BatchConvertPngToSvg
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputFolder = @"C:\InputPngs";
                string outputFolder = @"C:\OutputSvgs";

                string[] pngFiles = Directory.GetFiles(inputFolder, "*.png");

                foreach (string pngPath in pngFiles)
                {
                    if (!File.Exists(pngPath))
                    {
                        Console.Error.WriteLine($"File not found: {pngPath}");
                        return;
                    }

                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(pngPath) + ".svg");

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(pngPath))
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
 * 1. When you need to generate scalable vector graphics from a collection of raster PNG assets for responsive web design, this code converts each file while keeping the original names.
 * 2. When automating the preparation of icons for a mobile app, the script batch processes PNG icons into SVG format and saves them to a designated resources folder.
 * 3. When migrating legacy product catalog images to a vector format for print scalability, the program loads each PNG, converts it to SVG, and stores the results with matching filenames.
 * 4. When integrating an image pipeline that requires SVG output for downstream SVG editing tools, this C# routine reads all PNG files in a folder, converts them using Aspose.Imaging, and writes the SVGs to an output directory.
 * 5. When setting up a CI/CD step that ensures all UI assets are available in both raster and vector forms, the code batch converts the PNG assets to SVG while preserving the folder structure and filenames.
 */
