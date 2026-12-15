// HOW-TO: Fast SVG to BMP Conversion with Low Quality Rasterization in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\sample.svg";
        string outputPath = "Output\\sample.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                BmpOptions bmpOptions = new BmpOptions
                {
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = image.Width,
                        PageHeight = image.Height,
                        SmoothingMode = SmoothingMode.None,
                        TextRenderingHint = TextRenderingHint.SingleBitPerPixel
                    }
                };

                image.Save(outputPath, bmpOptions);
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
 * 1. When you need to quickly generate thumbnail BMP images from SVG icons for a web dashboard.
 * 2. When processing large batches of SVG graphics on a server and want to reduce CPU load by lowering rasterization quality.
 * 3. When converting SVG diagrams to BMP format for legacy applications that only support bitmap images, and speed is more important than visual fidelity.
 * 4. When creating preview images for an SVG library in a Windows desktop app where fast rendering is required.
 * 5. When automating image conversion in a CI pipeline and need a low‑quality BMP output to verify file existence without spending time on high‑resolution rendering.
 */
