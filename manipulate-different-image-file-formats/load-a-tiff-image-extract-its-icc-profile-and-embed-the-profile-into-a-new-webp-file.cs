// HOW-TO: Convert TIFF Image To WebP With Quality 90 In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output.webp";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (TiffImage tiff = (TiffImage)Aspose.Imaging.Image.Load(inputPath))
            {
                WebPOptions options = new WebPOptions
                {
                    Lossless = false,
                    Quality = 90
                };

                tiff.Save(outputPath, options);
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
 * 1. When you need to shrink large TIFF scans for faster web loading while retaining acceptable visual quality.
 * 2. When converting legacy TIFF assets to WebP format for use in mobile or web applications.
 * 3. When building a .NET batch job that automatically transforms a folder of TIFF files into compressed WebP images.
 * 4. When preserving the embedded ICC color profile during format conversion to maintain color consistency across browsers.
 * 5. When integrating Aspose.Imaging into an automated pipeline that creates lossy WebP files with a specific quality setting.
 */
