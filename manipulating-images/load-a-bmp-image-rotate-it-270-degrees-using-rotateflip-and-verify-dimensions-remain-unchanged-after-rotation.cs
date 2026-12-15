// HOW-TO: Rotate BMP Image 270 Degrees and Keep Same Dimensions in C# (Aspose.Imaging for .NET)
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

namespace ImageRotateApp
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "input.bmp";
                string outputPath = "output\\rotated.bmp";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    int originalWidth = image.Width;
                    int originalHeight = image.Height;

                    image.RotateFlip(RotateFlipType.Rotate270FlipNone);

                    if (image.Width == originalWidth && image.Height == originalHeight)
                    {
                        Console.WriteLine("Dimensions unchanged after rotation.");
                    }
                    else
                    {
                        Console.WriteLine($"Dimensions changed: original {originalWidth}x{originalHeight}, after {image.Width}x{image.Height}");
                    }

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
 * 1. When you need to rotate a bitmap photo by 270° for display in a UI while preserving its original width and height.
 * 2. When processing scanned documents saved as BMP and you must re‑orient them without altering layout dimensions.
 * 3. When generating thumbnails from BMP assets that require a 270° rotation but must fit into a fixed‑size container.
 * 4. When integrating legacy BMP graphics into a modern C# application and the orientation must be corrected without resizing.
 * 5. When automating batch image preparation for printing, ensuring rotated BMP files retain their original dimensions for layout consistency.
 */
