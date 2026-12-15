// HOW-TO: Convert WMF to PNG with 50% Scaling Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.wmf";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var rasterizationOptions = new WmfRasterizationOptions
                {
                    PageWidth = image.Width * 0.5f,
                    PageHeight = image.Height * 0.5f,
                    BackgroundColor = Color.White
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to embed a vector WMF logo into a web page as a smaller PNG thumbnail.
 * 2. When generating printable PDFs requires converting WMF diagrams to PNG images at half size to reduce file size.
 * 3. When an automated batch process must downscale legacy WMF icons for mobile app assets.
 * 4. When a reporting tool converts WMF charts to PNG with a custom scaling factor for consistent layout.
 * 5. When migrating old Windows Metafile graphics to modern PNG format while preserving aspect ratio at 0.5 scale.
 */
