// HOW-TO: Scale PNG Image with High Quality Bicubic Interpolation in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output\\scaled.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage source = (RasterImage)Image.Load(inputPath))
            {
                int newWidth = source.Width * 2;
                int newHeight = source.Height * 2;

                PngOptions options = new PngOptions();
                options.Source = new FileCreateSource(outputPath, false);

                using (Image dest = Image.Create(options, newWidth, newHeight))
                {
                    Graphics graphics = new Graphics(dest);
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.DrawImage(source, new Rectangle(0, 0, newWidth, newHeight));
                    dest.Save();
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
 * 1. When you need to enlarge a PNG thumbnail for printing while preserving smooth edges, you can use this code to double its size with high‑quality bicubic scaling.
 * 2. When generating responsive web graphics, developers can upscale source PNGs to larger resolutions without pixelation by applying the HighQualityBicubic interpolation mode.
 * 3. When preparing images for a slide deck, this approach lets you increase image dimensions while maintaining visual fidelity using Aspose.Imaging’s Graphics class.
 * 4. When converting legacy low‑resolution PNG assets to higher‑resolution versions for a mobile app, the code provides a simple C# solution that scales and saves the result.
 * 5. When automating batch processing of PNG files that require consistent scaling and anti‑aliasing, you can embed this routine in a .NET workflow to produce crisp, scaled outputs.
 */
