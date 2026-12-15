// HOW-TO: Extract Embedded Raster Images From SVG And Save As JPEG In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputFolder = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputFolder);

            using (Image image = Image.Load(inputPath))
            {
                var vectorImage = (VectorImage)image;
                var embeddedImages = vectorImage.GetEmbeddedImages();
                int index = 0;
                foreach (var embedded in embeddedImages)
                {
                    string outputPath = Path.Combine(outputFolder, $"image_{index++}.jpg");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    using (embedded)
                    {
                        var jpegOptions = new JpegOptions();
                        embedded.Image.Save(outputPath, jpegOptions);
                    }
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
 * 1. When you need to separate and reuse raster graphics embedded in an SVG logo for web optimization, you can extract them and convert to JPEG files.
 * 2. When a design workflow requires converting embedded PNG or BMP images inside an SVG illustration to JPEG for compatibility with legacy publishing systems, this code automates the process.
 * 3. When generating thumbnails for each raster element within an SVG map to display in a mobile app, extracting and saving them as JPEGs simplifies the workflow.
 * 4. When auditing an SVG asset library to identify and archive all embedded images in a standardized format, the code extracts each image and stores it as a JPEG file.
 * 5. When integrating SVG assets into a .NET application that only supports raster images, you can programmatically pull out the embedded pictures and convert them to JPEG for runtime rendering.
 */
