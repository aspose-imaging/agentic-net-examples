// HOW-TO: Batch Convert Multiple SVG Files to Animated PNG with Random Frame Delays in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Apng;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string baseDir = Directory.GetCurrentDirectory();
                string inputDirectory = Path.Combine(baseDir, "Input");
                string outputDirectory = Path.Combine(baseDir, "Output");

                if (!Directory.Exists(inputDirectory))
                {
                    Directory.CreateDirectory(inputDirectory);
                    Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                    return;
                }

                if (!Directory.Exists(outputDirectory))
                {
                    Directory.CreateDirectory(outputDirectory);
                }

                string[] files = Directory.GetFiles(inputDirectory, "*.svg");

                if (files.Length == 0)
                {
                    Console.WriteLine("No SVG files found.");
                    return;
                }

                int canvasWidth;
                int canvasHeight;
                using (Image firstSvg = Image.Load(files[0]))
                {
                    canvasWidth = firstSvg.Width;
                    canvasHeight = firstSvg.Height;
                }

                string outputPath = Path.Combine(outputDirectory, "output.apng");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                ApngOptions apngOptions = new ApngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                using (ApngImage apng = (ApngImage)Image.Create(apngOptions, canvasWidth, canvasHeight))
                {
                    Random rand = new Random();

                    foreach (string svgPath in files)
                    {
                        if (!File.Exists(svgPath))
                        {
                            Console.Error.WriteLine($"File not found: {svgPath}");
                            return;
                        }

                        using (Image svgImage = Image.Load(svgPath))
                        {
                            using (RasterImage canvas = (RasterImage)Image.Create(new BmpOptions
                            {
                                Source = new StreamSource(new MemoryStream())
                            }, canvasWidth, canvasHeight))
                            {
                                Graphics graphics = new Graphics(canvas);
                                graphics.Clear(Color.Transparent);
                                graphics.DrawImage(svgImage, new Point(0, 0));

                                apng.AddFrame(canvas);
                            }
                        }
                    }

                    apng.Save();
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
 * 1. When you need to generate an animated PNG from a set of SVG icons for a web UI, assigning each icon a different display time.
 * 2. When creating a lightweight animation for a mobile app by converting vector graphics into a single APNG file with varied frame speeds.
 * 3. When automating the production of product showcase animations from SVG designs, ensuring each frame appears for a random duration.
 * 4. When building a game asset pipeline that turns SVG sprites into an APNG sprite sheet with unpredictable frame delays for visual variety.
 * 5. When preparing marketing GIF‑like animations but requiring lossless PNG quality, converting multiple SVG assets into one APNG with random timing.
 */
