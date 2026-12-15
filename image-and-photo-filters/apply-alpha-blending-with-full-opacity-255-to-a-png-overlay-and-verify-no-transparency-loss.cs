// HOW-TO: Blend PNG Overlay onto Background with Full Opacity in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string backgroundPath = "background.png";
            string overlayPath = "overlay.png";
            string outputPath = "output.png";

            // Validate input files
            if (!File.Exists(backgroundPath))
            {
                Console.Error.WriteLine($"File not found: {backgroundPath}");
                return;
            }
            if (!File.Exists(overlayPath))
            {
                Console.Error.WriteLine($"File not found: {overlayPath}");
                return;
            }

            // Load images
            using (RasterImage background = (RasterImage)Image.Load(backgroundPath))
            using (RasterImage overlay = (RasterImage)Image.Load(overlayPath))
            {
                // Calculate center position
                int x = (background.Width - overlay.Width) / 2;
                int y = (background.Height - overlay.Height) / 2;
                var position = new Point(x, y);

                // Blend with full opacity (255)
                background.Blend(position, overlay, new Rectangle(0, 0, overlay.Width, overlay.Height), 255);

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                // Save preserving alpha channel
                var pngOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha
                };
                background.Save(outputPath, pngOptions);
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
 * 1. When you need to combine a logo PNG over a photo while keeping the logo fully opaque and preserving transparency in the final image.
 * 2. When you want to programmatically place a watermark PNG at the center of another image without losing its alpha channel.
 * 3. When you are generating composite graphics for a web app and must ensure the overlay blends correctly with full opacity.
 * 4. When you need to automate creation of product mockups by overlaying design assets onto background PNGs while retaining transparent backgrounds.
 * 5. When you are building a batch image processor that merges multiple PNG layers and must verify that no transparency is lost during saving.
 */
