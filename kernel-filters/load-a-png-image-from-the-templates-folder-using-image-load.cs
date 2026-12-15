// HOW-TO: Load PNG from Templates Folder and Save with Aspose Imaging C# (Aspose.Imaging for .NET)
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

namespace ImageLoaderApp
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "templates/input.png";
                string outputPath = "output/result.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    image.Save(outputPath);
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
 * 1. When you need to read a template PNG, modify it, and store the result in a specific output directory in a C# application.
 * 2. When an automated report generator must verify that a source image exists before processing it to avoid runtime errors.
 * 3. When you want to ensure the output folder is created automatically before saving a processed PNG file.
 * 4. When integrating Aspose.Imaging into a batch job that copies template images to a results folder without altering them.
 * 5. When building a web service that loads a PNG from a predefined location, performs minimal processing, and returns the saved file path.
 */
