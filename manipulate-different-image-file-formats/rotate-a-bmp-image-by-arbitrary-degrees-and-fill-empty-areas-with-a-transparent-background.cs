// HOW-TO: Rotate BMP Image by Arbitrary Angle with Transparent Background in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = Path.Combine("Output", "rotated.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                float angle = 45f;
                image.Rotate(angle, true, Color.Transparent);

                PngOptions options = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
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
 * 1. When you need to display a rotated BMP graphic on a web page without black corners, you can rotate it and output a PNG with transparent padding.
 * 2. When generating thumbnails for a game asset pipeline where the original BMP must be turned at custom angles and the empty space should remain invisible.
 * 3. When converting legacy BMP icons to modern PNG format while applying a specific rotation for UI alignment and preserving transparency.
 * 4. When preprocessing scanned documents saved as BMP to correct skew and keep the background transparent for overlay in a PDF.
 * 5. When creating composite images in a reporting tool that requires rotating BMP charts by non‑standard angles and merging them without opaque borders.
 */
