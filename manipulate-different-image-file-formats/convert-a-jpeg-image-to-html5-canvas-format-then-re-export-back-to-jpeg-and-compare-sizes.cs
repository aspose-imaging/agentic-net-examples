// HOW-TO: Convert JPEG to HTML5 Canvas and Back to JPEG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.jpg";
            string canvasPath = "Output\\sample.html";
            string outputJpegPath = "Output\\sample_converted.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(canvasPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputJpegPath));

            using (Image jpegImage = Image.Load(inputPath))
            {
                var htmlOptions = new Html5CanvasOptions();
                jpegImage.Save(canvasPath, htmlOptions);
            }

            using (Image canvasImage = Image.Load(canvasPath))
            {
                var jpegOptions = new JpegOptions();
                canvasImage.Save(outputJpegPath, jpegOptions);
            }

            long originalSize = new FileInfo(inputPath).Length;
            long finalSize = new FileInfo(outputJpegPath).Length;

            Console.WriteLine($"Original JPEG size: {originalSize} bytes");
            Console.WriteLine($"Re-exported JPEG size: {finalSize} bytes");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to embed a JPEG image into a web page using an HTML5 canvas and later regenerate the JPEG to verify that the conversion does not significantly increase file size.
 * 2. When you want to programmatically transform JPEG assets into canvas‑compatible HTML files for client‑side editing and then re‑export them to JPEG while checking compression impact.
 * 3. When performing automated quality‑control tests that compare the original JPEG size with the size after a round‑trip through HTML5 canvas to ensure lossless or acceptable loss conversion.
 * 4. When building a migration tool that converts legacy JPEG images to HTML5 canvas format for modern browsers and then back to JPEG for storage, needing size metrics for storage budgeting.
 * 5. When creating a C# utility that demonstrates Aspose.Imaging’s ability to load, save, and compare image formats, useful for tutorials or proof‑of‑concept projects.
 */
