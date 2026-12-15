// HOW-TO: Resize WebP Image to 1024x768 and Save Losslessly in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.webp";
            string outputPath = "Output\\resized.webp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                WebPImage webp = image as WebPImage;
                if (webp == null)
                {
                    Console.Error.WriteLine("Loaded image is not a WebP image.");
                    return;
                }

                webp.Resize(1024, 768);
                WebPOptions options = new WebPOptions
                {
                    Lossless = true
                };
                webp.Save(outputPath, options);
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
 * 1. When you need to generate a high‑quality thumbnail of a WebP photo for a responsive web page without introducing compression artifacts.
 * 2. When an e‑commerce platform must downscale product WebP images to a standard 1024×768 size while preserving lossless quality for catalog displays.
 * 3. When a mobile app processes user‑uploaded WebP screenshots, resizing them to fit a fixed layout and saving them losslessly for later editing.
 * 4. When a digital asset management system batch‑processes WebP files, converting them to a uniform resolution while keeping the original visual fidelity.
 * 5. When a server‑side C# service prepares WebP graphics for email newsletters, resizing them to 1024×768 and ensuring lossless compression to meet size constraints.
 */
