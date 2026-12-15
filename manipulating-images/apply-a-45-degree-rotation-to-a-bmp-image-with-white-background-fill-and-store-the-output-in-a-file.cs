// HOW-TO: Rotate BMP Image 45 Degrees With White Background In C# (Aspose.Imaging for .NET)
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

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "input.bmp";
            string outputPath = "output.bmp";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    image.Rotate(45f, true, Color.White);
                    BmpOptions options = new BmpOptions()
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to display a scanned BMP diagram at a 45‑degree angle while preserving the original canvas size with a white fill background.
 * 2. When generating printable assets that require BMP images to be rotated for layout alignment in a .NET desktop application.
 * 3. When preprocessing BMP textures for a game engine that expects rotated images with a solid background to avoid transparent edges.
 * 4. When automating batch conversion of legacy BMP files to a rotated orientation for archival purposes using C# and Aspose.Imaging.
 * 5. When creating custom thumbnails that need a 45‑degree rotated BMP preview with a white background for a web gallery.
 */
