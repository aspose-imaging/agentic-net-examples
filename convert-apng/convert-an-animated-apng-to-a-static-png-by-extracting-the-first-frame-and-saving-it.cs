// HOW-TO: Extract First Frame From Animated APNG and Save as PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.apng";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                ApngImage apng = image as ApngImage;
                if (apng != null && apng.PageCount > 0)
                {
                    using (RasterImage firstFrame = (RasterImage)apng.Pages[0])
                    {
                        PngOptions pngOptions = new PngOptions();
                        firstFrame.Save(outputPath, pngOptions);
                    }
                }
                else
                {
                    PngOptions pngOptions = new PngOptions();
                    image.Save(outputPath, pngOptions);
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
 * 1. When you need to generate a thumbnail from an animated APNG for a web gallery, you can extract the first frame and save it as a static PNG.
 * 2. When an email client only supports static images, you can convert an animated APNG attachment to a single‑frame PNG before embedding it.
 * 3. When processing user‑uploaded APNG files for a content‑management system, extracting the first frame lets you create a preview image without preserving animation.
 * 4. When generating PDF reports that require non‑animated graphics, you can convert the APNG’s initial frame to a PNG for inclusion.
 * 5. When optimizing storage by discarding animation, you can use Aspose.Imaging to keep only the first frame of an APNG as a PNG file.
 */
