// HOW-TO: Verify WebP to GIF Conversion Preserves Image Dimensions in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        string inputPath = "input.webp";
        string outputPath = "output\\output.gif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Load WebP image
            using (WebPImage webpImage = (WebPImage)Image.Load(inputPath))
            {
                int webpWidth = webpImage.Width;
                int webpHeight = webpImage.Height;

                // Save as GIF
                GifOptions gifOptions = new GifOptions();
                webpImage.Save(outputPath, gifOptions);
                
                // Load resulting GIF
                using (GifImage gifImage = (GifImage)Image.Load(outputPath))
                {
                    int gifWidth = gifImage.Width;
                    int gifHeight = gifImage.Height;

                    if (webpWidth == gifWidth && webpHeight == gifHeight)
                    {
                        Console.WriteLine($"Dimensions match: {webpWidth}x{webpHeight}");
                    }
                    else
                    {
                        Console.WriteLine($"Dimension mismatch: WebP {webpWidth}x{webpHeight} vs GIF {gifWidth}x{gifHeight}");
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
 * 1. When you need to ensure that converting a WebP graphic to GIF does not alter its width and height before uploading to a website.
 * 2. When an automated image pipeline must validate that the size of a GIF generated from a WebP source matches the original for consistent layout rendering.
 * 3. When a desktop application processes user‑provided WebP files and must guarantee that the resulting GIF thumbnails retain the exact dimensions for UI alignment.
 * 4. When a batch conversion tool needs to log any dimension mismatches between source WebP images and their GIF outputs for quality‑control reporting.
 * 5. When integrating Aspose.Imaging into a C# service that converts animated WebP assets to GIF while checking dimension integrity to avoid broken animation frames.
 */
