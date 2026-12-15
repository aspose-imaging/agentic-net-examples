// HOW-TO: Set Custom Hex Background Color for SVG to PNG Conversion in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Globalization;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

namespace SvgToPngWithBackground
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.svg";
                string outputPath = "output\\result.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                using (Image image = Image.Load(inputPath))
                {
                    var rasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = 800,
                        PageHeight = 600,
                        BackgroundColor = ParseHexColor("#FF00FF") // custom hex value
                    };

                    var pngOptions = new PngOptions
                    {
                        VectorRasterizationOptions = rasterizationOptions
                    };

                    image.Save(outputPath, pngOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }

        static Aspose.Imaging.Color ParseHexColor(string hex)
        {
            if (hex.StartsWith("#"))
                hex = hex.Substring(1);

            if (hex.Length == 6)
            {
                int r = int.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
                int g = int.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
                int b = int.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
                return Aspose.Imaging.Color.FromArgb(255, r, g, b);
            }
            if (hex.Length == 8)
            {
                int a = int.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
                int r = int.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
                int g = int.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
                int b = int.Parse(hex.Substring(6, 2), NumberStyles.HexNumber);
                return Aspose.Imaging.Color.FromArgb(a, r, g, b);
            }

            return Aspose.Imaging.Color.Transparent;
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate PNG thumbnails from SVG assets with a specific brand color as the background.
 * 2. When converting SVG icons for a web application and the design requires a magenta background defined by a hex code.
 * 3. When automating batch processing of SVG diagrams and you must ensure each PNG output uses a consistent custom background color.
 * 4. When preparing SVG graphics for print and the printer demands a solid background color specified in hexadecimal.
 * 5. When integrating Aspose.Imaging into a C# service that creates PNG images from user‑uploaded SVG files with a user‑selected background shade.
 */
