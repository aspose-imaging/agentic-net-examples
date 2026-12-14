// HOW-TO: Convert Multi‑Page TIFF to Infinite Loop Animated APNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        string inputPath = "input.tif";
        string outputPath = "output\\output.apng";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (TiffImage tiffImage = (TiffImage)Image.Load(inputPath))
            {
                var apngOptions = new ApngOptions
                {
                    LoopCount = 0 // 0 = infinite loop
                };
                tiffImage.Save(outputPath, apngOptions);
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
 * 1. When you need to display a scanned document as a looping animation on a website, you can convert the multi‑page TIFF into an APNG with an infinite loop using C# and Aspose.Imaging.
 * 2. When creating a product catalog preview where each page of a TIFF should play continuously as an animated image, this code generates an APNG that repeats forever.
 * 3. When generating animated email signatures that require a seamless loop of multiple TIFF frames, the conversion to an infinite‑loop APNG simplifies embedding in HTML.
 * 4. When building a desktop application that visualizes medical imaging slices as a continuously looping animation, converting the TIFF stack to an APNG provides smooth playback.
 * 5. When automating a batch process to turn archival multi‑page TIFFs into lightweight, web‑friendly animated PNGs that never stop, this C# snippet handles the conversion and sets the loop count to infinite.
 */
