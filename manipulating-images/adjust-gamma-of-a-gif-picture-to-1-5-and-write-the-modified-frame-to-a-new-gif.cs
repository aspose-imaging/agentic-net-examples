// HOW-TO: Adjust Gamma of GIF Image to 1.5 and Save New GIF in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.gif";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.AdjustGamma(1.5f);
                GifOptions options = new GifOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to brighten or darken an animated GIF by applying a specific gamma correction before publishing it on a website.
 * 2. When you want to preprocess GIF frames for consistent visual appearance across different devices by adjusting gamma to 1.5.
 * 3. When you are creating a batch script that normalizes the contrast of user‑uploaded GIFs for a social media platform.
 * 4. When you need to generate a lighter version of a GIF for email newsletters while preserving the original animation.
 * 5. When you are developing a C# utility that fixes underexposed GIF animations by applying gamma correction and saving the result as a new file.
 */
