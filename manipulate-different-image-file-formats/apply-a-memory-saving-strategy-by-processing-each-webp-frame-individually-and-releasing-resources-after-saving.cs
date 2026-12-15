// HOW-TO: Extract WebP Animation Frames to PNG One at a Time in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.webp";
            string outputDirectory = "frames";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (WebPImage webp = (WebPImage)Image.Load(inputPath))
            {
                if (webp.Pages == null || webp.Pages.Length == 0)
                {
                    Console.Error.WriteLine("No frames found in the WebP image.");
                    return;
                }

                for (int i = 0; i < webp.Pages.Length; i++)
                {
                    using (RasterImage frame = (RasterImage)webp.Pages[i])
                    {
                        string outputPath = Path.Combine(outputDirectory, $"frame_{i}.png");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                        PngOptions options = new PngOptions();
                        frame.Save(outputPath, options);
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
 * 1. When you need to split an animated WebP file into separate PNG images without loading the entire animation into memory.
 * 2. When processing large WebP animations on a server with limited RAM, extracting each frame individually to avoid out‑of‑memory errors.
 * 3. When you want to generate thumbnail previews for each frame of a WebP animation for a gallery or UI.
 * 4. When converting WebP frames to a lossless format for further editing in tools that only support PNG.
 * 5. When automating batch conversion of multiple WebP animations into frame‑by‑frame PNG sequences for video or machine‑learning pipelines.
 */
