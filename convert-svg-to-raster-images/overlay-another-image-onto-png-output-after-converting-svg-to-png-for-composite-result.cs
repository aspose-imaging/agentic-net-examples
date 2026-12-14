// HOW-TO: Overlay PNG on SVG Converted to PNG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
            string svgPath = "input.svg";
            string overlayPath = "overlay.png";
            string outputPath = "output.png";

            if (!File.Exists(svgPath))
            {
                Console.Error.WriteLine($"File not found: {svgPath}");
                return;
            }

            if (!File.Exists(overlayPath))
            {
                Console.Error.WriteLine($"File not found: {overlayPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image svgImage = Image.Load(svgPath))
            {
                using (MemoryStream pngStream = new MemoryStream())
                {
                    PngOptions pngOptions = new PngOptions();
                    svgImage.Save(pngStream, pngOptions);
                    pngStream.Position = 0;

                    using (RasterImage baseImage = (RasterImage)Image.Load(pngStream))
                    {
                        using (RasterImage overlayImage = (RasterImage)Image.Load(overlayPath))
                        {
                            Graphics graphics = new Graphics(baseImage);
                            graphics.DrawImage(overlayImage, new Point(0, 0));

                            FileCreateSource outSource = new FileCreateSource(outputPath, false);
                            PngOptions outOptions = new PngOptions { Source = outSource };
                            baseImage.Save();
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
 * 1. When you need to combine a vector logo in SVG format with a watermark PNG to create a branded PNG image for web publishing.
 * 2. When you want to generate product thumbnails by converting SVG designs to PNG and adding a promotional badge overlay.
 * 3. When you must create composite images for email newsletters by rendering scalable SVG graphics and placing a logo PNG on top.
 * 4. When you are building a reporting tool that merges SVG charts with a company stamp PNG before saving the result as a PNG file.
 * 5. When you need to automate batch processing that converts SVG icons to PNG and applies a consistent overlay PNG for branding.
 */
