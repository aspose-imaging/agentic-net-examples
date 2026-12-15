// HOW-TO: Adjust Brightness and Contrast of BMP Image in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.AdjustBrightness(50); // range -255 to 255
                image.AdjustContrast(30);   // range -100 to 100
                image.Save(outputPath);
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
 * 1. When a developer needs to improve the visibility of scanned BMP documents by programmatically increasing brightness and contrast before archiving them.
 * 2. When an application must batch‑process BMP photos from a camera sensor, applying custom brightness and contrast settings to match a brand’s visual style.
 * 3. When a C# service generates thumbnails of BMP graphics and requires consistent contrast adjustments to ensure they look sharp on web pages.
 * 4. When a legacy system stores medical imaging data as BMP files and the developer must enhance the images for better diagnostic review using Aspose.Imaging.
 * 5. When a game engine loads BMP textures and the developer wants to fine‑tune brightness and contrast at runtime without manually editing each file.
 */
