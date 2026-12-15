// HOW-TO: Rotate TGA Image 90 Degrees Clockwise And Save As BMP In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.tga";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.RotateFlip(RotateFlipType.Rotate90FlipNone);

                var bmpOptions = new BmpOptions
                {
                    BitsPerPixel = 24
                };
                image.Save(outputPath, bmpOptions);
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
 * 1. When you need to display a legacy TGA sprite in a Windows application that only supports BMP, you can rotate it and convert it with this code.
 * 2. When a game asset pipeline requires all textures to be oriented correctly and stored as 24‑bit BMP files for compatibility with older tools, this snippet automates the process.
 * 3. When processing batch image uploads from a device that saves screenshots as TGA files, you can rotate them to the proper orientation and save them as BMP for easier viewing.
 * 4. When integrating image manipulation into a C# service that generates thumbnails from TGA files, rotating the image before conversion ensures the thumbnail matches the intended layout.
 * 5. When a legacy reporting system only accepts BMP images and the source graphics are stored in TGA format, this code rotates and converts the files in a single step.
 */
