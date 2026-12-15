// HOW-TO: Add Red 5-Pixel Border to EMF and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input\\sample.emf";
            string outputPath = "output\\bordered.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image emfImage = Aspose.Imaging.Image.Load(inputPath))
            {
                int originalWidth = emfImage.Width;
                int originalHeight = emfImage.Height;

                int border = 5;
                int newWidth = originalWidth + border * 2;
                int newHeight = originalHeight + border * 2;

                using (Aspose.Imaging.RasterImage canvas = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Create(new PngOptions(), newWidth, newHeight))
                {
                    Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(canvas);
                    graphics.Clear(Aspose.Imaging.Color.White);
                    graphics.DrawImage(emfImage, border, border);

                    Aspose.Imaging.Pen pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Red, border);
                    graphics.DrawRectangle(pen, 0, 0, newWidth - 1, newHeight - 1);

                    canvas.Save(outputPath, new PngOptions());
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
 * 1. When you need to embed a vector‑based EMF logo in a web page and require a consistent red frame around it, this code adds the border and converts it to a PNG thumbnail.
 * 2. When generating printable reports that combine EMF diagrams with a colored outline for branding, the snippet creates a bordered PNG ready for inclusion in PDFs.
 * 3. When an application must display EMF icons with a highlighted edge in a Windows Forms UI, the code adds a red border and outputs a raster PNG that can be shown in picture boxes.
 * 4. When automating batch processing of EMF assets to meet a style guide that mandates a 5‑pixel red margin, this example shows how to programmatically apply the border and save each file as PNG.
 * 5. When converting legacy EMF drawings to a web‑friendly format while preserving a visual cue, the sample adds a red border and outputs a PNG that browsers can render without additional plugins.
 */
