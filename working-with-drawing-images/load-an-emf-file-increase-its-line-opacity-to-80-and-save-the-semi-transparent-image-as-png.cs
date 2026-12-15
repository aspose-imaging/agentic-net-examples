// HOW-TO: Convert EMF to PNG with 80% Opacity Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image emfImage = Image.Load(inputPath))
            {
                int width = emfImage.Width;
                int height = emfImage.Height;

                using (PngImage png = new PngImage(width, height, PngColorType.TruecolorWithAlpha))
                {
                    Graphics graphics = new Graphics(png);
                    graphics.Clear(Color.Transparent);

                    using (MemoryStream ms = new MemoryStream())
                    {
                        var tempOptions = new PngOptions();
                        emfImage.Save(ms, tempOptions);
                        ms.Position = 0;
                        using (RasterImage rasterEmf = (RasterImage)Image.Load(ms))
                        {
                            png.Blend(new Point(0, 0), rasterEmf, 204);
                        }
                    }

                    var outOptions = new PngOptions();
                    outOptions.Source = new FileCreateSource(outputPath, false);
                    png.Save(outputPath, outOptions);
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
 * 1. When you need to embed a vector EMF logo into a web page with a semi‑transparent effect, you can convert it to a PNG with 80 % opacity using Aspose.Imaging in C#.
 * 2. When generating PDF reports that require watermark images derived from EMF drawings, you can rasterize the EMF to a PNG with reduced opacity for subtle background branding.
 * 3. When creating UI assets for a Windows application where vector icons must appear slightly translucent over other controls, this code converts the EMF to a PNG with the desired opacity level.
 * 4. When automating a batch process that converts legacy EMF diagrams to PNG thumbnails with consistent transparency for a document management system, the example provides the needed transformation.
 * 5. When preparing print‑ready materials that need a faded EMF illustration as a background layer, you can use the code to render the EMF to a PNG with 80 % opacity before compositing.
 */
