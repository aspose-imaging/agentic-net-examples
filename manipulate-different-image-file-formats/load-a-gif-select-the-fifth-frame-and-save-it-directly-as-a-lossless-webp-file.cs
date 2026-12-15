// HOW-TO: Extract Fifth Frame From GIF and Save As Lossless WebP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\input.gif";
            string outputPath = "Output\\frame5.webp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image gifImageBase = Image.Load(inputPath))
            {
                GifImage gifImage = (GifImage)gifImageBase;

                if (gifImage.PageCount <= 4)
                {
                    Console.Error.WriteLine("GIF does not contain a fifth frame.");
                    return;
                }

                gifImage.ActiveFrame = (GifFrameBlock)gifImage.Pages[4];
                Image frame = (Image)gifImage.ActiveFrame;

                var webpOptions = new WebPOptions
                {
                    Lossless = true
                };

                frame.Save(outputPath, webpOptions);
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
 * 1. When you need to display a single high‑quality frame from an animated GIF on a web page that only supports WebP.
 * 2. When you want to create a thumbnail of a specific animation frame for a mobile app while keeping the image lossless.
 * 3. When you are converting legacy GIF assets to modern WebP format to reduce bandwidth but must preserve exact pixel data of a chosen frame.
 * 4. When you need to extract the fifth frame of a GIF for use in a game sprite sheet and store it in a lossless WebP file.
 * 5. When you are processing user‑uploaded GIFs and must isolate a particular frame for further analysis or machine‑learning preprocessing in C#.
 */
