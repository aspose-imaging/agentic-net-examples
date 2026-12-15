// HOW-TO: Resize SVG to 300x300 PNG with Lanczos Resampling in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output/output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.Resize(300, 300, ResizeType.LanczosResample);
                PngOptions options = new PngOptions();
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
 * 1. When you need to generate a 300 × 300 pixel PNG thumbnail from an SVG logo for a web page, this code quickly resizes the vector and saves it with high‑quality Lanczos resampling.
 * 2. When an e‑commerce platform must convert product SVG illustrations into fixed‑size PNG icons for mobile apps, the snippet provides a reliable C# solution.
 * 3. When a reporting tool requires consistent image dimensions, you can use this code to rasterize scalable SVG charts into 300 × 300 PNGs before embedding them in PDFs.
 * 4. When automating a CI pipeline that prepares assets for a game UI, the example resizes SVG assets to the exact pixel size and outputs PNG files using Aspose.Imaging.
 * 5. When a content management system needs to store user‑uploaded SVGs as standardized PNG previews, this routine ensures each preview is resized uniformly with Lanczos filtering.
 */
