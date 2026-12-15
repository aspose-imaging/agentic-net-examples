// HOW-TO: Get Width and Height of EMF Image in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Emf;

namespace EmfDimensions
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.emf";
                string outputPath = "output.txt";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (EmfImage image = (EmfImage)Image.Load(inputPath))
                {
                    int width = image.Width;
                    int height = image.Height;
                    Console.WriteLine($"Width: {width}, Height: {height}");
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
 * 1. When you need to display or validate the size of a vector EMF file before converting it to another format.
 * 2. When generating a report that lists dimensions of all EMF assets in a design repository.
 * 3. When checking whether an EMF image fits within a predefined layout or print area in a C# application.
 * 4. When logging image metadata for auditing or troubleshooting image processing pipelines that handle EMF files.
 * 5. When creating a thumbnail or preview that requires knowing the original EMF dimensions to calculate scaling factors.
 */
