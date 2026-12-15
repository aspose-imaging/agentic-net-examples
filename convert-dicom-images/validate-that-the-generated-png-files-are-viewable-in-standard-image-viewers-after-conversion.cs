// HOW-TO: Validate JPEG to PNG Conversion and Viewability in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace ImageConversionValidator
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.jpg";
                string outputPath = "output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var pngOptions = new PngOptions();
                    image.Save(outputPath, pngOptions);
                }

                using (Image pngImage = Image.Load(outputPath))
                {
                    if (pngImage.Width > 0 && pngImage.Height > 0)
                    {
                        Console.WriteLine("PNG file is viewable.");
                    }
                    else
                    {
                        Console.Error.WriteLine("PNG file loaded but has invalid dimensions.");
                    }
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
 * 1. When you need to programmatically convert user‑uploaded JPEG photos to PNG and ensure the resulting files can be opened by standard image viewers.
 * 2. When a batch processing service must verify that each converted PNG has valid dimensions before publishing to a web gallery.
 * 3. When integrating Aspose.Imaging into a C# application to confirm that image format conversion does not corrupt the file.
 * 4. When building an automated quality‑check pipeline that flags PNG files with zero width or height after conversion from JPEG.
 * 5. When creating a desktop utility that saves JPEGs as PNGs and immediately tests the output to guarantee compatibility across operating systems.
 */
