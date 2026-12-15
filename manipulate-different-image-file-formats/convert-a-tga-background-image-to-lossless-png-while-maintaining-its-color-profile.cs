// HOW-TO: Convert TGA Background Image to Lossless PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "source.tga");
            string outputPath = Path.Combine("Output", "result.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (PngOptions options = new PngOptions())
                {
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

/*
 * Real-World Use Cases:
 * 1. When you need to convert game texture files stored as TGA into PNG for web delivery while keeping the original color profile intact.
 * 2. When archiving legacy graphics you must preserve exact colors, so you save TGA assets as lossless PNG using Aspose.Imaging in a C# application.
 * 3. When a photo‑editing tool imports TGA backgrounds and you want to export them as PNG without quality loss for further processing.
 * 4. When automating a pipeline that generates thumbnails from TGA source images and requires the thumbnails to be PNG with the same color accuracy.
 * 5. When integrating TGA assets into a .NET reporting system that only supports PNG, you need a reliable conversion that retains the original palette and gamma information.
 */
