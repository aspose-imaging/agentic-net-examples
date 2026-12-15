// HOW-TO: Set DNG Image Background to White and Convert to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Dng;

class Program
{
    static void Main()
    {
        string inputPath = "input.dng";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (var image = (DngImage)Image.Load(inputPath))
            {
                image.BackgroundColor = Aspose.Imaging.Color.White;

                var pngOptions = new PngOptions();
                image.Save(outputPath, pngOptions);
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
 * 1. When a photographer needs to replace the transparent background of a raw DNG file with a solid white canvas before publishing it as a PNG on a website.
 * 2. When an e‑commerce platform converts product photos captured in DNG format to PNG with a white background to ensure consistent display across browsers.
 * 3. When a mobile app processes raw camera images and must generate PNG thumbnails that have a uniform white background for UI components.
 * 4. When a digital archivist standardizes legacy DNG assets by changing their background to white and saving them as PNG for long‑term preservation.
 * 5. When a batch‑processing script automates the preparation of DNG images for print by setting a white background and exporting them as PNG files.
 */
