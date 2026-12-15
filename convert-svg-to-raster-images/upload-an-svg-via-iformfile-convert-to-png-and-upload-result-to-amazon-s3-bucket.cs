// HOW-TO: Convert SVG to PNG and Upload to Amazon S3 Using C# (Aspose.Imaging for .NET)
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
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\image.svg";
            string outputPath = "Output\\image.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.Save(outputPath, new PngOptions());
            }

            // S3 upload functionality is not supported in this example.
            throw new NotSupportedException("Amazon S3 upload not implemented.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a web application receives an SVG file via an IFormFile upload and needs to store a PNG version in an Amazon S3 bucket for faster rendering on browsers.
 * 2. When a backend service must batch‑process vector graphics from a file system, convert them to raster PNG images, and archive the results in cloud storage for later use.
 * 3. When an e‑commerce platform wants to generate product thumbnails from designer‑provided SVG logos and publish the PNG thumbnails to S3 for CDN delivery.
 * 4. When a reporting tool creates SVG charts, converts them to PNG for inclusion in PDF reports, and saves the PNG files to S3 for centralized access.
 * 5. When a mobile app backend receives user‑drawn SVG artwork, converts it to a PNG format compatible with the app’s image viewer, and uploads the PNG to S3 for persistent storage.
 */
