// HOW-TO: Process Large Batch of PNG Images with OutOfMemory Handling in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "input";
            string outputFolder = "output";

            // Ensure the output directory exists
            Directory.CreateDirectory(outputFolder);

            string[] pngFiles = Directory.GetFiles(inputFolder, "*.png");

            foreach (string inputPath in pngFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + "_processed.png");

                // Ensure the directory for the output file exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                try
                {
                    using (Image image = Image.Load(inputPath))
                    {
                        // Example processing: simply save the image (could add resizing, etc.)
                        image.Save(outputPath);
                    }
                }
                catch (OutOfMemoryException oome)
                {
                    Console.Error.WriteLine($"Out of memory processing file {inputPath}: {oome.Message}");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error processing file {inputPath}: {ex.Message}");
                }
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
 * 1. When you need to convert or re‑save many high‑resolution PNG files without crashing your .NET application.
 * 2. When you must ensure each processed image is saved to a specific output folder while automatically creating missing directories.
 * 3. When you want to log missing source files and continue processing the rest of a large image collection.
 * 4. When you need to catch and report out‑of‑memory exceptions for individual PNG files in a batch job.
 * 5. When you are building a server‑side image pipeline that processes thousands of PNGs and must handle unexpected errors gracefully.
 */
