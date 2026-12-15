// HOW-TO: Batch Convert Multiple TIFF Files to WebP with Quality 90 in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded list of input TIFF paths
            string[] inputPaths = new string[]
            {
                @"C:\Images\image1.tif",
                @"C:\Images\image2.tif"
                // Add more paths as needed
            };

            foreach (var inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Determine output path: same folder, same name with .webp extension
                string outputPath = Path.ChangeExtension(inputPath, ".webp");

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Load the TIFF image
                using (Image image = Image.Load(inputPath))
                {
                    // Set WebP options with quality 90
                    var options = new WebPOptions
                    {
                        Quality = 90
                    };

                    // Save as WebP
                    image.Save(outputPath, options);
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

/*
 * Real-World Use Cases:
 * 1. When you need to reduce storage size of scanned TIFF documents by converting them to WebP while preserving visual quality.
 * 2. When automating a migration of legacy TIFF assets to a web‑friendly format for faster page loads.
 * 3. When processing a batch of medical imaging files and you want a consistent 90‑quality WebP output for downstream analysis.
 * 4. When building a command‑line tool that logs each conversion to verify successful transformation of multiple images.
 * 5. When integrating image conversion into a CI/CD pipeline to ensure all TIFF resources are optimized before deployment.
 */
