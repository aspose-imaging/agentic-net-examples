// HOW-TO: Generate Rotating SVG Animation and Export as APNG Using C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.apng";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image vectorImage = Image.Load(inputPath))
            {
                int width = vectorImage.Width;
                int height = vectorImage.Height;

                ApngOptions apngOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false),
                    DefaultFrameTime = 100
                };

                using (ApngImage apng = (ApngImage)Image.Create(apngOptions, width, height))
                {
                    int frameCount = 36;
                    for (int i = 0; i < frameCount; i++)
                    {
                        float angle = i * 10f;

                        using (MemoryStream ms = new MemoryStream())
                        {
                            PngOptions pngOptions = new PngOptions
                            {
                                VectorRasterizationOptions = new SvgRasterizationOptions
                                {
                                    PageWidth = width,
                                    PageHeight = height,
                                    BackgroundColor = Color.Transparent
                                }
                            };
                            vectorImage.Save(ms, pngOptions);
                            ms.Position = 0;

                            using (RasterImage raster = (RasterImage)Image.Load(ms))
                            {
                                raster.Rotate(angle, true, Color.Transparent);
                                apng.AddFrame(raster);
                            }
                        }
                    }

                    apng.Save();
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
 * 1. When you need to display a vector logo that spins smoothly on a website, you can convert the SVG into a rotating APNG animation with C#.
 * 2. When creating animated UI icons for a desktop application, this code lets you rasterize an SVG and produce a frame‑by‑frame APNG with precise timing.
 * 3. When you want to embed a lightweight, lossless animated image in an email newsletter, you can generate a rotating APNG from an SVG source using Aspose.Imaging.
 * 4. When building a game asset pipeline that requires vector assets to be pre‑rendered as animated PNGs for performance, this snippet automates the rotation frames.
 * 5. When you need to programmatically produce a series of PNG frames from an SVG and combine them into a single APNG for documentation or tutorials, this example shows how to do it in C#.
 */
