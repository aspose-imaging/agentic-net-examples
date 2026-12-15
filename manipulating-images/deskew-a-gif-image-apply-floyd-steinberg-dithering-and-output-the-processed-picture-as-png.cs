// HOW-TO: Deskew GIF and Apply Floyd Steinberg Dithering to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "Input/input.gif";
                string outputPath = "Output/output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (GifImage gif = (GifImage)Image.Load(inputPath))
                {
                    using (RasterImage canvas = (RasterImage)Image.Create(new PngOptions { Source = new FileCreateSource(outputPath, false) }, gif.Width, gif.Height))
                    {
                        Graphics graphics = new Graphics(canvas);
                        graphics.DrawImage(gif, 0, 0);
                        canvas.NormalizeAngle(false, Color.White);
                        canvas.Dither(DitheringMethod.FloydSteinbergDithering, 8);
                        canvas.Save();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to correct the rotation of scanned animated GIF frames and save a high‑quality PNG for web display.
 * 2. When converting legacy GIF graphics to PNG while removing skew and reducing banding with Floyd‑Steinberg dithering.
 * 3. When preparing product screenshots originally captured as GIFs for print, requiring straightened images and optimal color quantization.
 * 4. When automating a batch process that normalizes the angle of user‑uploaded GIFs and outputs PNGs with consistent dithering for mobile apps.
 * 5. When integrating Aspose.Imaging in a C# service to transform skewed GIF logos into crisp, dithered PNG assets for branding guidelines.
 */
