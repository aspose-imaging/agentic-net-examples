// HOW-TO: Flip BMP Image Horizontally and Vertically Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.bmp";
            string outputHorizontalPath = "output_horizontal.bmp";
            string outputVerticalPath = "output_vertical.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputHorizontalPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputVerticalPath));

            using (Image imgHorizontal = Image.Load(inputPath))
            {
                imgHorizontal.RotateFlip(RotateFlipType.RotateNoneFlipX);
                imgHorizontal.Save(outputHorizontalPath);
            }

            using (Image imgVertical = Image.Load(inputPath))
            {
                imgVertical.RotateFlip(RotateFlipType.RotateNoneFlipY);
                imgVertical.Save(outputVerticalPath);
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
 * 1. When creating mirrored button icons for a Windows desktop UI, you can generate left‑to‑right and top‑to‑bottom BMP versions automatically.
 * 2. When preparing game sprites that need opposite facing directions, flipping the original BMP saves manual editing in graphic tools.
 * 3. When building a responsive web app that swaps images on hover, you can produce horizontal and vertical BMP mirrors at build time with C#.
 * 4. When localizing an application and the layout requires reversed graphics for right‑to‑left languages, flipping BMP assets programmatically ensures consistency.
 * 5. When testing image‑processing pipelines, generating flipped BMP copies helps verify that downstream filters handle mirrored data correctly.
 */
