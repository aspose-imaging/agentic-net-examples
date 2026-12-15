// HOW-TO: Get BMP Image Width and Height in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
            string inputPath = "input.bmp";
            string outputPath = "output.txt";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                int width = image.Width;
                int height = image.Height;

                Console.WriteLine($"Width: {width}, Height: {height}");

                using (var writer = new StreamWriter(outputPath))
                {
                    writer.WriteLine($"Width: {width}");
                    writer.WriteLine($"Height: {height}");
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
 * 1. When you need to read a BMP file and determine its pixel size before resizing or cropping it in a C# application.
 * 2. When you want to validate that uploaded BMP images meet specific width and height requirements for a web portal.
 * 3. When you are generating a report that lists the dimensions of a batch of BMP assets stored on disk.
 * 4. When you need to feed image dimensions into a downstream algorithm, such as layout calculation or thumbnail generation, using Aspose.Imaging.
 * 5. When you are troubleshooting image processing pipelines and need to log the original BMP dimensions to a text file for debugging.
 */
