// HOW-TO: Convert BMP to PSD with 8‑Bit Indexed Palette in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.bmp");
            string outputPath = Path.Combine("Output", "sample.psd");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                Color[] paletteColors = new Color[256];
                for (int i = 0; i < 256; i++)
                {
                    byte value = (byte)i;
                    paletteColors[i] = Color.FromArgb(255, value, value, value);
                }

                using (PsdOptions options = new PsdOptions())
                {
                    options.ColorMode = ColorModes.Indexed;
                    options.Palette = new ColorPalette(paletteColors);

                    image.Save(outputPath, options);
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
 * 1. When you need to export a bitmap image to Photoshop format while preserving a limited 256‑color palette for compatibility with older PSD files.
 * 2. When you are generating PSD files programmatically from BMP assets for a design pipeline that requires indexed color mode.
 * 3. When you must create a grayscale PSD with a custom palette for printing workflows that only support 8‑bit indexed images.
 * 4. When you want to batch‑convert BMP icons into PSD layers that can be edited in Photoshop without losing color indexing.
 * 5. When you are building a .NET service that transforms user‑uploaded BMP files into PSD files with a specific palette for downstream image analysis.
 */
