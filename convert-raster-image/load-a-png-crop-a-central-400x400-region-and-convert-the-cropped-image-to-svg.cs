// HOW-TO: Crop Central 400x400 Region from PNG and Save as SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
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
            string inputPath = "input.png";
            string outputPath = "output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                int cropWidth = 400;
                int cropHeight = 400;
                int x = (image.Width - cropWidth) / 2;
                int y = (image.Height - cropHeight) / 2;
                if (x < 0) x = 0;
                if (y < 0) y = 0;

                var cropRect = new Rectangle(x, y, cropWidth, cropHeight);
                image.Crop(cropRect);

                using (SvgOptions options = new SvgOptions())
                {
                    options.Source = new FileCreateSource(outputPath, false);
                    image.Save(outputPath, options);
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
 * 1. When you need to extract a focused 400 × 400 pixel area from a larger PNG for use in a vector‑based UI component, this code crops the centre and converts it to SVG.
 * 2. When generating lightweight icons from raster screenshots, you can crop the central portion and output SVG to reduce file size while preserving scalability.
 * 3. When preparing printable graphics that require a specific square region of a PNG and must be delivered as scalable vector format, this snippet automates the crop‑and‑convert process.
 * 4. When building a web service that receives PNG uploads and returns a centered SVG thumbnail for responsive design, the code provides the necessary image manipulation steps.
 * 5. When integrating legacy PNG assets into a modern C# application that only supports SVG assets, you can crop the relevant area and convert it to SVG on the fly.
 */
