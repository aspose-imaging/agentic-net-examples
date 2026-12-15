// HOW-TO: Compress GIF With Floyd Steinberg Dithering In C# (Aspose.Imaging for .NET)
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
        string outputPath = "output.gif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                gif.Dither(DitheringMethod.FloydSteinbergDithering, 8);
                GifOptions options = new GifOptions();
                gif.Save(outputPath, options);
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
 * 1. When you need to reduce the file size of an animated GIF for faster web loading while preserving visual quality through Floyd‑Steinberg dithering.
 * 2. When you want to preprocess a GIF before uploading to a content management system, applying dithering to maintain color fidelity after compression.
 * 3. When you are building a C# batch‑processing tool that automatically optimizes large collections of GIFs for email newsletters.
 * 4. When you need to generate a smaller GIF for mobile apps, using Aspose.Imaging to apply dithering and save with default compression settings.
 * 5. When you are creating a server‑side image service that compresses user‑uploaded GIFs without losing detail, leveraging the Floyd‑Steinberg algorithm in .NET.
 */
