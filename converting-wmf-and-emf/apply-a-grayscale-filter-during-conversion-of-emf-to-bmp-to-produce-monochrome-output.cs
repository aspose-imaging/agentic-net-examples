// HOW-TO: Convert EMF to BMP with Grayscale Filter in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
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
            string inputPath = "Input/input.emf";
            string outputPath = "Output/output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (BmpOptions bmpOptions = new BmpOptions())
            {
                bmpOptions.Source = new FileCreateSource(outputPath, false);
                using (Image emfImage = Image.Load(inputPath))
                {
                    int width = emfImage.Width;
                    int height = emfImage.Height;

                    using (RasterImage canvas = (RasterImage)Image.Create(bmpOptions, width, height))
                    {
                        Graphics graphics = new Graphics(canvas);
                        graphics.Clear(Aspose.Imaging.Color.White);
                        graphics.DrawImage(emfImage, 0, 0, width, height);
                        canvas.Grayscale();
                        canvas.Save();
                    }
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
 * 1. When you need to generate monochrome BMP thumbnails from vector EMF diagrams for legacy reporting systems.
 * 2. When preparing EMF drawings for black‑and‑white laser printers that only accept BMP files.
 * 3. When archiving technical schematics as low‑size grayscale BMPs to reduce storage while preserving readability.
 * 4. When converting EMF logos to BMP assets for a UI that requires a single‑channel image for consistent theming.
 * 5. When processing EMF charts into grayscale BMPs for machine‑learning models that expect single‑channel input.
 */
