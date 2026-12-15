// HOW-TO: Create Indexed Color PSD with Custom Palette in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "Output\\output.psd";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Color[] paletteColors = new Color[]
            {
                Color.FromArgb(255, 0, 0, 0),
                Color.FromArgb(255, 255, 255, 255)
            };
            ColorPalette palette = new ColorPalette(paletteColors);

            PsdOptions options = new PsdOptions();
            options.Source = new FileCreateSource(outputPath, false);
            options.ColorMode = Aspose.Imaging.FileFormats.Psd.ColorModes.Indexed;
            options.Palette = palette;

            int width = 200;
            int height = 200;

            using (var psd = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(psd);
                graphics.Clear(paletteColors[0]);
                Pen pen = new Pen(paletteColors[1]);
                graphics.DrawRectangle(pen, new Rectangle(10, 10, 180, 180));
                psd.Save();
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
 * 1. When you need to generate a small Photoshop file that uses only two colors for icons or UI elements.
 * 2. When you want to programmatically create a PSD with an indexed palette to reduce file size for web assets.
 * 3. When you have to export a diagram or schematic as a PSD while preserving a specific color map defined by your application.
 * 4. When you are building a batch process that creates layered PSD templates with a fixed set of brand colors.
 * 5. When you need to draw simple vector shapes onto a PSD in C# and ensure the image uses a custom indexed color table for compatibility with older Photoshop versions.
 */
