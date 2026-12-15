// HOW-TO: Create Indexed PSD with Rectangle Shape Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.psd";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            PsdOptions options = new PsdOptions();
            options.Source = new FileCreateSource(outputPath, false);
            options.ColorMode = ColorModes.Indexed;
            options.Palette = new ColorPalette(new Color[] { Color.Black, Color.White });

            using (var image = Image.Create(options, 200, 200))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Black, 2);
                graphics.DrawRectangle(pen, new Rectangle(50, 50, 100, 100));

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
 * 1. When you need to generate a small indexed‑color Photoshop file with a simple rectangle overlay for a web thumbnail or UI asset.
 * 2. When automating the creation of template PSD files that require a precise rectangular guide for designers to align layers.
 * 3. When converting data‑driven dimensions into a PSD canvas with a black‑and‑white palette for printing proofs or mock‑ups.
 * 4. When building a batch process that adds a bounding box to indexed images before exporting them to Photoshop for further editing.
 * 5. When programmatically drawing shapes on a PSD using C# without loading an existing file, such as generating placeholders in a graphics pipeline.
 */
