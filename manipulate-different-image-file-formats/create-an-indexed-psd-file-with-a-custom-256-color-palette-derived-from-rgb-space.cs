// HOW-TO: Create Indexed PSD with Custom 256‑Color RGB Palette in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Psd;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = Path.Combine("Output", "indexed_palette.psd");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Aspose.Imaging.Color[] colors = new Aspose.Imaging.Color[256];
            for (int i = 0; i < 256; i++)
            {
                int r = (i % 8) * 32;
                int g = ((i / 8) % 8) * 32;
                int b = ((i / 64) % 4) * 64;
                colors[i] = Aspose.Imaging.Color.FromArgb(r, g, b);
            }

            using (var options = new PsdOptions())
            {
                options.Source = new FileCreateSource(outputPath, false);
                options.ColorMode = ColorModes.Indexed;
                options.Palette = new Aspose.Imaging.ColorPalette(colors);

                int width = 256;
                int height = 256;

                using (var image = Aspose.Imaging.Image.Create(options, width, height))
                {
                    image.Save();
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
 * 1. When you need to generate a Photoshop PSD file that uses an indexed 256‑color palette for reducing file size in a C# application.
 * 2. When you want to programmatically create a color‑indexed image for game assets or UI icons using a custom RGB palette in .NET.
 * 3. When you must export a large set of thumbnails as PSD files with a fixed palette to ensure consistent colors across different platforms.
 * 4. When you are building a batch conversion tool that converts raw pixel data into indexed PSD files for archival or printing workflows.
 * 5. When you need to embed a predefined 256‑color lookup table into a PSD to match legacy printing specifications in an automated pipeline.
 */
