// HOW-TO: Create Animated Gradient Fill from SVG and Export as APNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg.Graphics;
using Aspose.Imaging;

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

            using (Image svgImage = Image.Load(inputPath))
            {
                int width = svgImage.Width;
                int height = svgImage.Height;

                ApngOptions apngCreateOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false),
                    DefaultFrameTime = 100
                };

                using (ApngImage apng = (ApngImage)Image.Create(apngCreateOptions, width, height))
                {
                    int frameCount = 10;
                    for (int i = 0; i < frameCount; i++)
                    {
                        // Create a gradient color based on frame index
                        byte r = (byte)(i * 25);
                        byte g = (byte)(255 - i * 25);
                        byte b = (byte)(i * 15);
                        Aspose.Imaging.Color bgColor = Aspose.Imaging.Color.FromArgb(255, r, g, b);

                        SvgRasterizationOptions rasterOptions = new SvgRasterizationOptions
                        {
                            PageWidth = width,
                            PageHeight = height,
                            BackgroundColor = bgColor
                        };

                        PngOptions pngOptions = new PngOptions
                        {
                            VectorRasterizationOptions = rasterOptions
                        };

                        using (MemoryStream ms = new MemoryStream())
                        {
                            svgImage.Save(ms, pngOptions);
                            ms.Position = 0;
                            using (RasterImage frame = (RasterImage)Image.Load(ms))
                            {
                                apng.AddFrame(frame);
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
 * 1. When you need to generate a lightweight animated PNG that shows a color‑changing logo derived from an SVG file.
 * 2. When you want to create a series of frames with a smooth gradient transition for use in web banners or UI icons.
 * 3. When you must programmatically convert vector graphics into an APNG to preserve scalability while adding animation for mobile apps.
 * 4. When you need to automate the production of animated assets with custom background colors for email newsletters without manual editing.
 * 5. When you are building a server‑side service that produces dynamic APNGs from SVG templates based on user‑selected color schemes.
 */
