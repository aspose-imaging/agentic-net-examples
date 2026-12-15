// HOW-TO: Batch Convert WMF Files to BMP in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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

namespace BatchWmfToBmp
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputFolder = @"C:\InputWmf";
                string outputFolder = @"C:\OutputBmp";

                // Ensure output directory exists
                Directory.CreateDirectory(outputFolder);

                // Get all WMF files in the input folder
                string[] wmfFiles = Directory.GetFiles(inputFolder, "*.wmf");

                foreach (string wmfPath in wmfFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(wmfPath))
                    {
                        Console.Error.WriteLine($"File not found: {wmfPath}");
                        return;
                    }

                    // Determine output BMP path
                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(wmfPath) + ".bmp");

                    // Ensure the directory for the output file exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load WMF image
                    using (Image image = Image.Load(wmfPath))
                    {
                        // Save as BMP preserving original dimensions
                        image.Save(outputPath);
                    }

                    Console.WriteLine($"Converted: {wmfPath} -> {outputPath}");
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
 * 1. When you need to migrate a collection of legacy WMF icons to BMP format for use in a Windows application that only supports raster images.
 * 2. When an automated build process must convert all vector WMF assets in a directory to BMP while keeping their original size for consistent UI layout.
 * 3. When a reporting tool requires BMP screenshots of WMF diagrams and you want to generate them in bulk with C#.
 * 4. When you are preparing image assets for a third‑party service that accepts only BMP files and you must preserve the exact dimensions of each source WMF.
 * 5. When you want to create a simple command‑line utility that scans a folder, converts each WMF to BMP, and logs the conversion results for audit purposes.
 */
