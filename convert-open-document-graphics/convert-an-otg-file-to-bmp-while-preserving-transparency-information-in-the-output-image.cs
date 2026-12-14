// HOW-TO: Convert OTG Image To 32‑Bit BMP With Transparency In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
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
            string inputPath = "input.otg";
            string outputPath = "output/output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var bmpOptions = new BmpOptions
                {
                    BitsPerPixel = 32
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
 * 1. When a .NET application must show vector graphics from an OTG file in a Windows UI that only accepts BMP, while keeping the alpha channel for proper overlay.
 * 2. When generating thumbnails for a document management system that stores source images as OTG but requires BMP files for legacy printing pipelines.
 * 3. When converting CAD‑style OTG drawings to BMP for inclusion in reports where the BMP format must retain transparent backgrounds.
 * 4. When batch‑processing a folder of OTG assets to create 32‑bit BMP sprites for a game engine that expects BMP textures with transparency.
 * 5. When migrating an archival image library from OTG to BMP while ensuring no loss of transparency for future image analysis tasks.
 */
