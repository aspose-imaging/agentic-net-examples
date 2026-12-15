// HOW-TO: Create Indexed PSD with 256‑Color Grayscale Palette in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Psd;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "Output\\output.psd";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 800;
            int height = 600;

            Color[] paletteColors = new Color[256];
            for (int i = 0; i < 256; i++)
            {
                byte v = (byte)i;
                paletteColors[i] = Color.FromArgb(v, v, v);
            }

            PsdOptions options = new PsdOptions
            {
                Source = new FileCreateSource(outputPath, false),
                ColorMode = ColorModes.Indexed,
                Palette = new ColorPalette(paletteColors)
            };

            using (var image = Image.Create(options, width, height))
            {
                image.Save();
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
 * 1. When you need to generate a Photoshop PSD file that uses an indexed color mode with a custom 256‑color grayscale palette for memory‑efficient graphics in a C# application.
 * 2. When exporting large batches of thumbnails to PSD while keeping file size low by using indexed colors and a predefined palette.
 * 3. When creating assets for legacy Photoshop scripts that require an indexed palette rather than full RGB.
 * 4. When building a server‑side image service that produces PSD files compatible with older Photoshop versions that only support 8‑bit indexed images.
 * 5. When converting scientific or medical grayscale images into PSD format while preserving exact pixel values via a custom palette.
 */
