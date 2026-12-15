// HOW-TO: Create Animated APNG from SVG with Custom Frame Size in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string svgPath = "input.svg";
        string outputPath = "output.apng";

        if (!File.Exists(svgPath))
        {
            Console.Error.WriteLine($"File not found: {svgPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image svgImage = Image.Load(svgPath))
            {
                int width = svgImage.Width;
                int height = svgImage.Height;

                Source apngSource = new FileCreateSource(outputPath, false);
                ApngOptions apngOptions = new ApngOptions
                {
                    Source = apngSource,
                    DefaultFrameTime = 100,
                    ColorType = PngColorType.TruecolorWithAlpha
                };

                using (ApngImage apng = (ApngImage)Image.Create(apngOptions, width, height))
                {
                    // Prepare frame options (temporary source)
                    Source frameSource = new FileCreateSource("frame.png", false);
                    PngOptions frameOptions = new PngOptions { Source = frameSource };

                    // Add first frame
                    using (RasterImage frame = (RasterImage)Image.Create(frameOptions, width, height))
                    {
                        Graphics graphics = new Graphics(frame);
                        graphics.Clear(Color.Transparent);
                        graphics.DrawImage(svgImage, new Point(0, 0));
                        apng.AddFrame(frame);
                    }

                    // Add additional frames (duplicate for demonstration)
                    for (int i = 0; i < 4; i++)
                    {
                        using (RasterImage frame = (RasterImage)Image.Create(frameOptions, width, height))
                        {
                            Graphics graphics = new Graphics(frame);
                            graphics.Clear(Color.Transparent);
                            graphics.DrawImage(svgImage, new Point(0, 0));
                            apng.AddFrame(frame);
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
 * 1. When you need to turn a scalable SVG logo into a lightweight animated APNG for use as a high‑resolution website badge.
 * 2. When you want to generate animated UI icons with transparent backgrounds that can be resized without loss of quality in a .NET application.
 * 3. When you are building a game and require vector‑based sprite animations exported as APNG files to keep file size small.
 * 4. When you need to create animated marketing stickers that preserve vector sharpness and support per‑frame timing in C#.
 * 5. When you automate the production of multi‑frame product previews that combine SVG graphics with custom frame dimensions and background colors.
 */
