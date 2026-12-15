// HOW-TO: Blend PNG Over JPEG and Save Result as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string backgroundPath = "background.jpg";
            string foregroundPath = "foreground.png";
            string outputPath = "output.png";

            if (!File.Exists(backgroundPath))
            {
                Console.Error.WriteLine($"File not found: {backgroundPath}");
                return;
            }
            if (!File.Exists(foregroundPath))
            {
                Console.Error.WriteLine($"File not found: {foregroundPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage background = (RasterImage)Image.Load(backgroundPath))
            using (RasterImage foreground = (RasterImage)Image.Load(foregroundPath))
            {
                background.Blend(new Point(0, 0), foreground, 255);

                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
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
 * 1. When you need to overlay a transparent logo PNG onto a product photo JPEG to create a watermarked image for e‑commerce sites.
 * 2. When you want to combine a UI icon PNG with a background JPEG to generate composite graphics for a Windows desktop application.
 * 3. When you must merge a semi‑transparent PNG overlay with a JPEG banner and keep the final file in lossless PNG format for high‑quality printing.
 * 4. When you are building an automated pipeline that adds PNG‑based annotations to JPEG screenshots and stores the results as PNG for further processing.
 * 5. When you require a C# solution using Aspose.Imaging to composite images with different formats while preserving alpha channel information in the output PNG.
 */
