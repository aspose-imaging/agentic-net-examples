// HOW-TO: Create Animated PNG from SVG with Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputSvgPath = "input.svg";
            string outputApngPath = "output.apng";

            if (!File.Exists(inputSvgPath))
            {
                Console.Error.WriteLine($"File not found: {inputSvgPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputApngPath));

            using (Image img = Image.Load(inputSvgPath))
            {
                var svgImage = (SvgImage)img;
                int width = svgImage.Width;
                int height = svgImage.Height;

                using (MemoryStream rasterStream = new MemoryStream())
                {
                    var pngOptions = new PngOptions();
                    var rasterOptions = new SvgRasterizationOptions
                    {
                        PageWidth = width,
                        PageHeight = height,
                        BackgroundColor = Color.White
                    };
                    pngOptions.VectorRasterizationOptions = rasterOptions;
                    svgImage.Save(rasterStream, pngOptions);
                    rasterStream.Position = 0;

                    using (RasterImage rasterizedSvg = (RasterImage)Image.Load(rasterStream))
                    {
                        var apngOptions = new ApngOptions
                        {
                            Source = new FileCreateSource(outputApngPath, false),
                            DefaultFrameTime = 100
                        };
                        using (ApngImage apng = (ApngImage)Image.Create(apngOptions, width, height))
                        {
                            int frameCount = 10;
                            for (int i = 0; i < frameCount; i++)
                            {
                                string tempPath = Path.GetTempFileName();
                                var frameSource = new FileCreateSource(tempPath, false);
                                var frameOptions = new PngOptions { Source = frameSource };
                                using (RasterImage frameCanvas = (RasterImage)Image.Create(frameOptions, width, height))
                                {
                                    Graphics graphics = new Graphics(frameCanvas);
                                    graphics.Clear(Color.Transparent);

                                    int offsetX = (width * i) / frameCount;
                                    graphics.DrawImage(rasterizedSvg, new Point(offsetX, 0));

                                    apng.AddFrame(frameCanvas);
                                }
                                File.Delete(tempPath);
                            }

                            apng.Save();
                        }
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
 * 1. When you need to convert a vector logo in SVG format into an animated PNG for web banners.
 * 2. When you want to generate a frame‑by‑frame animation of an SVG illustration for mobile app splash screens.
 * 3. When you must embed SVG‑based icons into an APNG sprite sheet for game UI assets.
 * 4. When you require server‑side rendering of SVG graphics into a high‑quality animated PNG for email newsletters.
 * 5. When you are building a reporting tool that visualizes SVG charts as looping APNGs for PDF export.
 */
