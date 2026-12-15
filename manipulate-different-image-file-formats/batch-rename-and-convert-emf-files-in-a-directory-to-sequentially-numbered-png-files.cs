// HOW-TO: Batch rename and convert EMF files to sequential PNGs in C# (Aspose.Imaging for .NET)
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

namespace BatchConvertEmfToPng
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = @"C:\InputEmf";
                string outputDirectory = @"C:\OutputPng";

                // Ensure the output directory exists
                Directory.CreateDirectory(outputDirectory);

                string[] emfFiles = Directory.GetFiles(inputDirectory, "*.emf");

                int counter = 1;
                foreach (string inputPath in emfFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string outputFileName = $"{counter}.png";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);

                    // Ensure the directory for the output file exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new PngOptions();
                        image.Save(outputPath, options);
                    }

                    counter++;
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
 * 1. When you need to process a folder of vector EMF drawings and generate numbered PNG thumbnails for a web gallery.
 * 2. When an automated build script must rename and convert legacy EMF assets to PNG for inclusion in a mobile app.
 * 3. When migrating design files from a Windows reporting system to a cross‑platform format and require sequential filenames for batch processing.
 * 4. When creating a PDF report that references images by index, you can first convert EMF charts to PNGs with incremental names.
 * 5. When a CI pipeline must validate that all EMF files in a repository can be rendered as PNGs and stored with predictable numeric names.
 */
