// HOW-TO: Convert JPEG to PNG with Error Handling in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                PngOptions options = new PngOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to batch‑process user‑uploaded photos, converting JPEGs to PNGs while safely handling missing files or I/O errors.
 * 2. When an application must store images in a lossless format for further editing, and you want to ensure runtime exceptions are logged instead of crashing.
 * 3. When integrating Aspose.Imaging into a web service that receives JPEGs and returns PNGs, you need robust error handling for invalid paths.
 * 4. When automating a migration of legacy JPEG assets to PNG for better compression, and you must create target folders on the fly without manual setup.
 * 5. When building a desktop tool that converts images and you want to display clear error messages if the source image cannot be loaded.
 */
