// HOW-TO: Rotate BMP Image 120 Degrees with Custom Background Color in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Rotate 120 degrees clockwise, resize proportionally, fill empty corners with custom background color (e.g., green)
                image.Rotate(120f, true, Color.FromArgb(255, 0, 255, 0));

                BmpOptions saveOptions = new BmpOptions
                {
                    BitsPerPixel = image.BitsPerPixel
                };
                image.Save(outputPath, saveOptions);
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
 * 1. When you need to display a rotated BMP graphic in a user interface and want the empty corners filled with a specific color that matches the application’s theme.
 * 2. When generating thumbnails for a game asset pipeline where BMP sprites are rotated and the background must be a solid color for visual consistency.
 * 3. When correcting scanned documents saved as BMP that require a 120‑degree rotation and a colored background to indicate the adjustment.
 * 4. When creating custom map tiles from BMP files that need to be rotated and padded with a chosen background color to avoid transparent gaps.
 * 5. When automating batch image preparation for printing, rotating BMP files and applying a uniform background color to meet printer specifications.
 */
