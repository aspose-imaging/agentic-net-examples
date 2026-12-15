// HOW-TO: Batch Convert PNG Images With Progress Bar In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output directories
            string inputDirectory = @"C:\Images\Input";
            string outputDirectory = @"C:\Images\Output";

            // Get all PNG files in the input directory (including subfolders)
            string[] pngFiles = Directory.GetFiles(inputDirectory, "*.png", SearchOption.AllDirectories);
            int totalFiles = pngFiles.Length;
            int processedFiles = 0;

            foreach (string inputPath in pngFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                // Load the PNG image
                using (Image image = Image.Load(inputPath))
                {
                    // Determine output path preserving relative subfolders
                    string relativePath = Path.GetRelativePath(inputDirectory, inputPath);
                    string outputPath = Path.Combine(outputDirectory, relativePath);

                    // Ensure the output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? outputDirectory);

                    // Save the image as PNG (could apply options if needed)
                    PngOptions options = new PngOptions();
                    image.Save(outputPath, options);
                }

                processedFiles++;

                // Update progress bar
                int percent = totalFiles == 0 ? 100 : (processedFiles * 100) / totalFiles;
                Console.Write($"\rProcessed {processedFiles}/{totalFiles} ({percent}%)");
            }

            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to process thousands of PNG files and show real‑time progress in a console application.
 * 2. When you want to preserve the original folder structure while batch‑saving PNG images to a new location.
 * 3. When you must ensure each PNG file exists before loading to avoid runtime errors during bulk conversion.
 * 4. When you require a simple way to monitor the percentage of images processed in long‑running image pipelines.
 * 5. When you need to create a reliable batch image workflow that automatically creates missing output directories.
 */
