// HOW-TO: Flip GIF Horizontally and Rotate 15 Degrees to Byte Array in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.gif";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                // Flip horizontally
                gif.RotateFlip(RotateFlipType.RotateNoneFlipX);
                // Rotate 15 degrees with proportional resize and white background
                gif.Rotate(15f, true, Color.White);

                using (MemoryStream ms = new MemoryStream())
                {
                    GifOptions options = new GifOptions();
                    gif.Save(ms, options);
                    byte[] resultBytes = ms.ToArray();
                    Console.WriteLine($"Result byte array length: {resultBytes.Length}");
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
 * 1. When you need to mirror an animated GIF and tilt it slightly before sending it over a web API as a byte stream.
 * 2. When generating thumbnail previews that require a horizontal flip and a 15‑degree rotation for a mobile app’s gallery view.
 * 3. When preprocessing user‑uploaded GIFs for a social‑media platform that stores images in memory before saving to a database.
 * 4. When creating custom GIF stickers that must be flipped and rotated, then embedded directly into a PDF without writing intermediate files.
 * 5. When performing on‑the‑fly image transformations in a serverless function that returns the modified GIF as a byte array response.
 */
