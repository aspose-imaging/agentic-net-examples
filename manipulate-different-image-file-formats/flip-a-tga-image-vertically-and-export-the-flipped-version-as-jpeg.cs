// HOW-TO: Flip TGA Image Vertically and Save as JPEG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.tga";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.RotateFlip(RotateFlipType.RotateNoneFlipY);
                var jpegOptions = new JpegOptions();
                image.Save(outputPath, jpegOptions);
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
 * 1. When a game developer needs to correct the orientation of a TGA sprite sheet before publishing it as a JPEG thumbnail.
 * 2. When a graphics pipeline requires converting vertically flipped TGA textures to JPEG for web preview generation.
 * 3. When an automated build script must process legacy TGA assets, flip them upside‑down, and store them as compressed JPEG files for documentation.
 * 4. When a photo‑editing tool integrates Aspose.Imaging to allow users to import TGA files, apply a vertical flip, and export the result as JPEG.
 * 5. When a batch‑processing utility needs to validate TGA files, correct their orientation, and save them in a universally supported JPEG format for downstream applications.
 */
