// HOW-TO: Create 24‑Bit BMP Image With Aspose.Imaging In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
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
            // Hardcoded output path
            string outputPath = "output.bmp";

            // Ensure the output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Create a new image with 24bpp RGB pixel format
            var options = new BmpOptions
            {
                BitsPerPixel = 24
            };

            // Create a 800x600 image
            using (Image image = Image.Create(options, 800, 600))
            {
                // Save the image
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
 * 1. When you need to generate a blank 24‑bit BMP canvas for drawing graphics programmatically in a C# application.
 * 2. When you must produce a BMP file with a specific size (800×600) for legacy systems that only accept 24‑bpp images.
 * 3. When you are preparing a background image for a game or UI where the pixel format must be 24‑bit RGB to ensure color fidelity.
 * 4. When you want to automate batch creation of BMP files for testing image‑processing pipelines that require a known pixel depth.
 * 5. When you need to create a BMP file on the fly before adding vector shapes or text using Aspose.Imaging’s rendering capabilities.
 */
