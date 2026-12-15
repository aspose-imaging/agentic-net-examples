// HOW-TO: Extract All Frames From WebP Animation And Save As BMP In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.webp";
            string outputDir = "output_frames";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            using (Image image = Image.Load(inputPath))
            {
                WebPImage webp = image as WebPImage;
                if (webp == null)
                {
                    Console.Error.WriteLine("The loaded image is not a WebP image.");
                    return;
                }

                for (int i = 0; i < webp.Pages.Length; i++)
                {
                    Image frame = webp.Pages[i];
                    string outputPath = Path.Combine(outputDir, $"frame_{i}.bmp");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    frame.Save(outputPath, new BmpOptions());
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
 * 1. When you need to convert animated WebP stickers into individual BMP frames for further editing in Windows applications.
 * 2. When processing a WebP sprite sheet to extract each frame for use in a game engine that only supports BMP textures.
 * 3. When generating thumbnails from each frame of a WebP animation to store in a legacy database that requires BMP format.
 * 4. When performing pixel‑level analysis on each frame of a WebP animation by first converting them to BMP for compatibility with analysis libraries.
 * 5. When preparing frame‑by‑frame documentation of an animated WebP file by exporting each frame as a separate BMP image.
 */
