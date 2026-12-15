// HOW-TO: Blend PNG Overlay onto Center of BMP and Save as TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string backgroundPath = "background.bmp";
            string overlayPath = "overlay.png";
            string outputPath = "result.tiff";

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

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load images
            using (RasterImage background = (RasterImage)Image.Load(backgroundPath))
            using (RasterImage overlay = (RasterImage)Image.Load(overlayPath))
            {
                // Calculate center position
                int x = (background.Width - overlay.Width) / 2;
                int y = (background.Height - overlay.Height) / 2;
                var position = new Point(x, y);
                var overlayRect = new Rectangle(0, 0, overlay.Width, overlay.Height);
                byte alpha = 127; // moderate transparency

                // Blend overlay onto background
                background.Blend(position, overlay, overlayRect, alpha);

                // Save as TIFF
                var tiffOptions = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);
                background.Save(outputPath, tiffOptions);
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
 * 1. When you need to watermark a BMP photograph with a semi‑transparent PNG logo placed exactly in the middle and deliver the final image as a compressed TIFF file.
 * 2. When generating printable marketing material that requires a PNG graphic to be centered on a BMP background and saved in LZW‑compressed TIFF for high‑quality output.
 * 3. When creating batch scripts that automatically combine scanned BMP pages with a PNG overlay such as a stamp or signature, positioning it centrally before archiving as TIFF.
 * 4. When developing a .NET application that must merge a PNG badge onto a BMP template at the center and store the result in a TIFF format compatible with document management systems.
 * 5. When preparing GIS or medical images where a BMP map needs a centrally placed PNG annotation layer and the combined image must be exported as a TIFF for further analysis.
 */
