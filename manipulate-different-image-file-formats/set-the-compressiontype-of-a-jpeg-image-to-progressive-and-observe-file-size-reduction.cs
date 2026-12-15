// HOW-TO: How To Convert JPEG To Progressive JPEG For Smaller File Size In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.jpg";
            string outputPath = "Output/sample_progressive.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (JpegImage image = (JpegImage)Image.Load(inputPath))
            {
                JpegOptions options = new JpegOptions
                {
                    CompressionType = JpegCompressionMode.Progressive
                };
                image.Save(outputPath, options);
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
 * 1. When you need to serve web images that load progressively, improving perceived speed while reducing the file size.
 * 2. When optimizing photos for a mobile app to lower data consumption and accelerate download times.
 * 3. When preparing product pictures for an e‑commerce site that requires progressive JPEGs for better user experience on slow connections.
 * 4. When archiving large photo libraries and want to shrink storage requirements without altering image dimensions.
 * 5. When building a batch processing pipeline that converts existing JPEGs to progressive format to meet SEO and performance guidelines.
 */
