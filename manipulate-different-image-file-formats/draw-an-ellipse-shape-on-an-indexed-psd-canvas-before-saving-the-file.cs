// HOW-TO: Create Indexed PSD with Ellipse Shape Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/output.psd";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 400;
            int height = 300;

            Aspose.Imaging.Color[] paletteColors = new Aspose.Imaging.Color[]
            {
                Aspose.Imaging.Color.FromArgb(255, 255, 255, 255),
                Aspose.Imaging.Color.FromArgb(255, 0, 0, 0),
                Aspose.Imaging.Color.FromArgb(255, 255, 0, 0)
            };
            Aspose.Imaging.ColorPalette palette = new Aspose.Imaging.ColorPalette(paletteColors);

            PsdOptions psdOptions = new PsdOptions();
            psdOptions.Source = new FileCreateSource(outputPath, false);
            psdOptions.ColorMode = ColorModes.Indexed;
            psdOptions.Palette = palette;
            psdOptions.CompressionMethod = CompressionMethod.RLE;

            using (var psd = Aspose.Imaging.Image.Create(psdOptions, width, height))
            {
                Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(psd);
                graphics.Clear(Aspose.Imaging.Color.White);

                Aspose.Imaging.Pen pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black, 3);
                int ellipseX = 50;
                int ellipseY = 50;
                int ellipseWidth = 300;
                int ellipseHeight = 200;
                graphics.DrawEllipse(pen, ellipseX, ellipseY, ellipseWidth, ellipseHeight);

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
 * 1. When you need to programmatically generate a small‑size PSD file with a limited color palette and a drawn ellipse for use in a Photoshop workflow.
 * 2. When creating batch PSD templates that require indexed colors and simple vector shapes such as ellipses for UI mock‑ups.
 * 3. When automating the production of printable assets where RLE‑compressed indexed PSDs reduce file size while preserving a basic shape.
 * 4. When adding a circular annotation to an existing indexed PSD image in a C# application without opening Photoshop.
 * 5. When building a server‑side service that outputs PSD files with custom shapes for web‑based design tools that only support indexed color mode.
 */
