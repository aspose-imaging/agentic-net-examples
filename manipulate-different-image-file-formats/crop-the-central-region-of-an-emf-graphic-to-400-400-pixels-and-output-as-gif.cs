// HOW-TO: Crop Center of EMF to 400x400 and Save as GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Emf;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.emf";
        string outputPath = "output.gif";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (EmfImage emf = (EmfImage)Image.Load(inputPath))
            {
                int cropWidth = 400;
                int cropHeight = 400;
                int left = (emf.Width - cropWidth) / 2;
                int top = (emf.Height - cropHeight) / 2;

                var rect = new Rectangle(left, top, cropWidth, cropHeight);
                emf.Crop(rect);

                GifOptions gifOptions = new GifOptions();
                emf.Save(outputPath, gifOptions);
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
 * 1. When you need to extract a fixed‑size thumbnail from a vector EMF logo for web display as a GIF.
 * 2. When generating preview images of EMF diagrams where only the central portion should be shown in a 400 × 400 pixel GIF.
 * 3. When converting legacy EMF reports into GIFs while trimming the image to a square region for consistent UI layout.
 * 4. When creating email attachments that require a small, centered GIF snapshot of a larger EMF chart.
 * 5. When automating batch processing of EMF assets to produce uniformly sized GIF icons for a Windows application toolbar.
 */
