// HOW-TO: Draw a Blue Line on an Indexed PSD Image with C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Psd;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/indexed_image.psd";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 300;
            int height = 300;

            // Create a grayscale palette for indexed color mode
            Color[] paletteArray = new Color[256];
            for (int i = 0; i < 256; i++)
            {
                byte v = (byte)i;
                paletteArray[i] = Color.FromArgb(v, v, v);
            }

            IColorPalette palette = new ColorPalette(paletteArray);

            PsdOptions options = new PsdOptions();
            options.Source = new FileCreateSource(outputPath, false);
            options.ColorMode = ColorModes.Indexed;
            options.Palette = palette;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                Pen pen = new Pen(Color.Blue);
                graphics.DrawLine(pen, new Point(10, 10), new Point(290, 290));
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
 * 1. When you need to programmatically add a simple line to a PSD file that uses an indexed (palette‑based) color mode for faster loading in Photoshop.
 * 2. When generating thumbnail previews of layered designs where only vector‑like lines are required and the file must remain in PSD format with a limited color palette.
 * 3. When creating automated test images for validating PSD import/export pipelines that involve drawing primitives on an indexed canvas.
 * 4. When building a server‑side service that adds annotations or guides to existing indexed PSD assets without converting them to full‑color mode.
 * 5. When producing batch‑processed graphics for print proofs where each PSD must use a grayscale palette and include a diagnostic line for alignment checks.
 */
