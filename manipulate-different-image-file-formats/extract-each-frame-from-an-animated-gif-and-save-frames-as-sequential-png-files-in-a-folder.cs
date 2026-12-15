// HOW-TO: Extract Each Frame From Animated GIF And Save As PNG In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;

public class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputGifPath = "input.gif";
            string outputFolder = "Frames";

            if (!File.Exists(inputGifPath))
            {
                Console.Error.WriteLine($"File not found: {inputGifPath}");
                return;
            }

            Directory.CreateDirectory(outputFolder);

            using (GifImage gif = (GifImage)Image.Load(inputGifPath))
            {
                int frameCount = gif.PageCount;
                for (int i = 0; i < frameCount; i++)
                {
                    gif.ActiveFrame = (GifFrameBlock)gif.Pages[i];
                    string outputPath = Path.Combine(outputFolder, $"frame_{i}.png");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    PngOptions pngOptions = new PngOptions();
                    gif.Save(outputPath, pngOptions);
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
 * 1. When you need to extract each frame of an animated GIF into separate PNG files for editing or analysis using Aspose.Imaging in C#.
 * 2. When you want to generate individual PNG thumbnails from every GIF frame to display in a web gallery or UI.
 * 3. When you are preparing frame‑by‑frame assets for a game or animation pipeline that requires lossless PNG images.
 * 4. When you must archive or compare specific GIF frames for quality‑control or visual regression testing by saving them as PNG.
 * 5. When you need to convert GIF frames to PNG to apply lossless compression before uploading them to a CDN.
 */
