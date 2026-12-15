// HOW-TO: Convert WMF to Progressive JPEG for Faster Browser Loading in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/sample.wmf";
        string outputPath = "Output/sample.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (JpegOptions jpegOptions = new JpegOptions())
                {
                    jpegOptions.CompressionType = JpegCompressionMode.Progressive;
                    jpegOptions.Quality = 90;
                    image.Save(outputPath, jpegOptions);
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
 * 1. When you need to display legacy WMF vector graphics on a website and want the images to load progressively for a smoother user experience.
 * 2. When you are building a C# batch‑processing tool that converts a collection of WMF files into JPEGs with adjustable quality for storage optimization.
 * 3. When you must serve product catalog thumbnails that originate as WMF files but require progressive JPEGs to reduce perceived load time on mobile browsers.
 * 4. When you are integrating Aspose.Imaging into a .NET web application to automatically transform uploaded WMF drawings into web‑friendly JPEGs with progressive compression.
 * 5. When you want to replace static WMF icons with progressive JPEGs to enable incremental rendering in browsers that support progressive JPEG decoding.
 */
