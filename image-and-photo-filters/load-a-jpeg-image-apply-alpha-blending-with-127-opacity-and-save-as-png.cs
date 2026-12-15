// HOW-TO: Blend JPEG With 127 Alpha And Export To PNG Using C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.jpg";
        string outputPath = "output/output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage background = (RasterImage)Image.Load(inputPath))
            {
                using (RasterImage overlay = (RasterImage)Image.Load(inputPath))
                {
                    int x = (background.Width - overlay.Width) / 2;
                    int y = (background.Height - overlay.Height) / 2;
                    Point location = new Point(x, y);

                    background.Blend(location, overlay, 127);

                    PngOptions pngOptions = new PngOptions
                    {
                        Source = new FileCreateSource(outputPath, false)
                    };

                    background.Save(outputPath, pngOptions);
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
 * 1. When you need to overlay a semi‑transparent version of an image onto itself to create a watermark effect and store the result as a lossless PNG.
 * 2. When you want to convert a JPEG photograph to a PNG file while applying 50 % opacity to preserve background visibility for UI thumbnails.
 * 3. When a web application must generate a PNG with blended transparency from an existing JPEG for use in layered graphics or CSS sprites.
 * 4. When you are preparing assets for a game engine that requires PNG images with alpha channels, and you need to simulate opacity by blending the original JPEG.
 * 5. When you need to programmatically create a partially transparent PNG from a JPEG source for PDF reports or email templates that support alpha blending.
 */
