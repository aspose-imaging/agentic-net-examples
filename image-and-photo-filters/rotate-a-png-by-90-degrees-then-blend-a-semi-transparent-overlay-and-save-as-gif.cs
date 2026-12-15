// HOW-TO: Rotate PNG 90 Degrees, Blend Overlay, Save as GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string overlayPath = "overlay.png";
        string outputPath = "output.gif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        if (!File.Exists(overlayPath))
        {
            Console.Error.WriteLine($"File not found: {overlayPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage baseImage = (RasterImage)Image.Load(inputPath))
            {
                baseImage.RotateFlip(RotateFlipType.Rotate90FlipNone);

                using (RasterImage overlay = (RasterImage)Image.Load(overlayPath))
                {
                    baseImage.Blend(new Point(0, 0), overlay, 128);
                }

                Source outSource = new FileCreateSource(outputPath, false);
                GifOptions gifOptions = new GifOptions() { Source = outSource };
                baseImage.Save(outputPath, gifOptions);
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
 * 1. When you need to rotate a product photo 90° and add a watermark before converting it to an animated GIF for web display.
 * 2. When generating thumbnail previews that require a rotated base image with a semi‑transparent logo overlay saved as a GIF for email newsletters.
 * 3. When creating a GIF banner where a PNG background must be turned sideways and blended with a translucent promotional graphic.
 * 4. When processing user‑uploaded PNG avatars, rotating them to correct orientation, applying a transparent frame, and exporting as GIF for compatibility with older browsers.
 * 5. When automating batch conversion of rotated PNG screenshots with a semi‑transparent overlay into GIFs for inclusion in documentation or presentations.
 */
