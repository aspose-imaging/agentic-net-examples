// HOW-TO: Check Transparency of PNG Converted From PSD in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Psd;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.psd";
            string tempPngPath = "temp.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Convert PSD to PNG (preserve alpha)
            using (Image psdImage = Image.Load(inputPath))
            {
                PngOptions pngOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    Source = new FileCreateSource(tempPngPath, false)
                };
                psdImage.Save(tempPngPath, pngOptions);
            }

            // Verify transparency in the generated PNG
            using (RasterImage pngImage = (RasterImage)Image.Load(tempPngPath))
            {
                int[] argbPixels = pngImage.LoadArgb32Pixels(pngImage.Bounds);
                bool hasTransparency = false;
                foreach (int pixel in argbPixels)
                {
                    int alpha = (pixel >> 24) & 0xFF;
                    if (alpha != 255)
                    {
                        hasTransparency = true;
                        break;
                    }
                }
                Console.WriteLine(hasTransparency ? "Image has transparency." : "Image is fully opaque.");
            }

            // Ensure output directory exists and save final PNG
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            using (Image finalImage = Image.Load(tempPngPath))
            {
                PngOptions finalOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    Source = new FileCreateSource(outputPath, false)
                };
                finalImage.Save(outputPath, finalOptions);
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
 * 1. When you need to ensure a PSD layer with alpha is retained after converting to PNG for web publishing.
 * 2. When validating that exported PNG assets from design files contain proper transparency before uploading to a content management system.
 * 3. When automating a batch process that converts Photoshop files to PNG and must skip images that are fully opaque.
 * 4. When generating thumbnails from PSD files and need to confirm the presence of transparent pixels to apply background blending.
 * 5. When integrating Aspose.Imaging in a C# application to verify transparency before further image compositing or printing.
 */
