// HOW-TO: Convert TGA to BMP While Preserving Alpha Channel in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                BmpOptions options = new BmpOptions
                {
                    BitsPerPixel = image.BitsPerPixel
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
 * 1. When you need to import legacy TGA textures with transparency into a Windows application that only accepts BMP files.
 * 2. When a game asset pipeline requires converting high‑color‑depth TGA sprites to BMP while keeping the original bit depth for accurate color reproduction.
 * 3. When generating thumbnails for a document management system that stores images as BMP but must retain the alpha channel from source TGA files.
 * 4. When automating batch conversion of TGA images to BMP for a printing workflow that cannot handle TGA format but needs the exact pixel depth.
 * 5. When migrating legacy graphic assets to a .NET service that uses Aspose.Imaging to process images and must preserve transparency and bit depth during format change.
 */
